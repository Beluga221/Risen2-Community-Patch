#pragma once
#include "Profile.h"
#include <objbase.h>
#include <xmllite.h>
#include <shlwapi.h>
#include <charconv>
#include <memory>
#include <vector>
#pragma comment(lib,"xmllite.lib")
#pragma comment(lib,"shlwapi.lib")

namespace r2::frameOptions {
struct Release {
    void operator()(IUnknown* p) const noexcept { p->Release(); }
};

// Read each file once. Never open external XML resources or accept a prefix
// of a file that has been truncated during a settings change.
template<class Visitor>
bool readXml(const wstring& path,Visitor visit) {
    Handle file(CreateFileW(path.c_str(),GENERIC_READ,FILE_SHARE_READ|FILE_SHARE_DELETE,
        nullptr,OPEN_EXISTING,FILE_FLAG_OPEN_REPARSE_POINT,nullptr));
    LARGE_INTEGER size{};
    if(!file || !GetFileSizeEx(file.h,&size) || size.QuadPart<=0 || size.QuadPart>4000000) return false;
    std::vector<BYTE> bytes(size.LowPart);
    DWORD count=0;
    if(!ReadFile(file.h,bytes.data(),size.LowPart,&count,nullptr) || count!=size.LowPart) return false;
    std::unique_ptr<IStream,Release> stream(SHCreateMemStream(bytes.data(),count));
    IXmlReader* raw=nullptr;
    if(!stream || FAILED(CreateXmlReader(IID_PPV_ARGS(&raw),nullptr))) return false;
    std::unique_ptr<IXmlReader,Release> reader(raw);
    if(FAILED(reader->SetProperty(XmlReaderProperty_DtdProcessing,DtdProcessing_Prohibit)) ||
       FAILED(reader->SetProperty(XmlReaderProperty_ConformanceLevel,XmlConformanceLevel_Document)) ||
       FAILED(reader->SetInput(stream.get()))) return false;
    XmlNodeType type;
    HRESULT hr;
    while((hr=reader->Read(&type))==S_OK) {
        if(type!=XmlNodeType_Element && type!=XmlNodeType_Text) continue;
        UINT depth=0;
        if(FAILED(reader->GetDepth(&depth)) || !visit(*reader,type,depth)) return false;
    }
    return hr==S_FALSE;
}

inline bool named(IXmlReader& reader,const wchar_t* expected) {
    const wchar_t* name=nullptr;
    UINT uriSize=0;
    const wchar_t* uri=nullptr;
    return SUCCEEDED(reader.GetNamespaceUri(&uri,&uriSize)) && uriSize==0 &&
        reader.GetQualifiedName(&name,nullptr)==S_OK && name && !wcscmp(name,expected);
}
inline wstring attribute(IXmlReader& reader,const wchar_t* key) {
    if(reader.MoveToAttributeByName(key,nullptr)!=S_OK) return {};
    const wchar_t* data=nullptr;
    UINT length=0;
    if(reader.GetValue(&data,&length)!=S_OK || !data || length>64) return {};
    wstring value(data,length);
    if(reader.MoveToElement()!=S_OK) return {};
    return value;
}

inline bool optedIn(const wstring& path) {
    // Same format as Preferences.Snapshot. Only Limit60 (8), optionally
    // combined with Cache (1) and Window (2), opts into native pacing.
    enum class Part { Root, Before, Applied };
    Part part=Part::Root;
    bool before=false,applied=false;
    bool ok=readXml(path,[&](IXmlReader& reader,XmlNodeType type,UINT depth) {
        if(type==XmlNodeType_Text) {
            if(depth!=2 || part==Part::Root) return false;
            if(part==Part::Before) before=true;
            else applied=true;
            return true;
        }
        if(depth==0) {
            if(!named(reader,L"R2CP") || attribute(reader,L"v")!=L"1") return false;
            const auto flags=attribute(reader,L"flags");
            return flags==L"8" || flags==L"9" || flags==L"10" || flags==L"11";
        }
        if(depth!=1 || reader.IsEmptyElement()) return false;
        if(part==Part::Root && named(reader,L"Vorher")) part=Part::Before;
        else if(part==Part::Before && before && named(reader,L"Angewendet")) part=Part::Applied;
        else return false;
        return true;
    });
    return ok && before && applied;
}

inline double number(const wstring& text) {
    // Match the invariant decimal separator regardless of the game's locale.
    const auto start=text.find_first_not_of(L" \t\r\n");
    if(start==wstring::npos) return 0;
    const auto last=text.find_last_not_of(L" \t\r\n");
    std::string ascii;
    for(size_t i=start;i<=last;++i) {
        if(text[i]>127) return 0;
        ascii.push_back(static_cast<char>(text[i]));
    }
    double result=0;
    const char* end=ascii.data()+ascii.size();
    const auto parsed=std::from_chars(ascii.data()+(ascii[0]=='+' ? 1 : 0),end,result);
    return parsed.ec==std::errc{} && parsed.ptr==end && result>=1 && result<=60 ? result : 0;
}

inline double configuredRate(const wstring& path) {
    bool inEngine=false,foundEngine=false,foundTimer=false;
    double rate=0;
    bool ok=readXml(path,[&](IXmlReader& reader,XmlNodeType type,UINT depth) {
        if(type!=XmlNodeType_Element) return true;
        if(depth==0) return named(reader,L"options");
        if(depth==1) {
            inEngine=named(reader,L"Engine");
            if(inEngine && foundEngine) return false;
            if(inEngine) foundEngine=true;
        }
        if(depth==2 && inEngine && named(reader,L"Timer")) {
            if(foundTimer) return false;
            foundTimer=true;
            rate=number(attribute(reader,L"MaxFPS"));
        }
        return true;
    });
    return ok ? rate : 0;
}
}

namespace r2 {
inline double frameLimit(const std::wstring& configDir) noexcept {
    try {
        if(frameOptions::optedIn(configDir+L"\\R2CP-Einstellungen.xml"))
            return frameOptions::configuredRate(configDir+L"\\ConfigUser.xml");
    } catch(...) {} // An optional setting must never interrupt the game or counters.
    return 0;
}
}
