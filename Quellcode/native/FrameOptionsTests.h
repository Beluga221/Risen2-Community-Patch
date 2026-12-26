#pragma once
#include "FrameOptions.h"
#include <stdexcept>

static void testFrameOptions(const std::wstring& folder) {
    const auto config=folder+L"\\ConfigUser.xml";
    const auto history=folder+L"\\R2CP-Einstellungen.xml";
    if(GetFileAttributesW(config.c_str())!=INVALID_FILE_ATTRIBUTES ||
       GetFileAttributesW(history.c_str())!=INVALID_FILE_ATTRIBUTES)
        throw std::runtime_error("frame test requires a clean fixture directory");
    auto write=[](const std::wstring& path,const std::string& data) {
        r2::Handle file(CreateFileW(path.c_str(),GENERIC_WRITE,0,nullptr,CREATE_ALWAYS,
            FILE_ATTRIBUTE_NORMAL,nullptr));
        DWORD written=0;
        if(!file || !WriteFile(file.h,data.data(),static_cast<DWORD>(data.size()),&written,nullptr) ||
           written!=data.size()) throw std::runtime_error("frame settings fixture");
    };
    auto enable=[&](int flags) {
        write(history,"<R2CP v=\"1\" flags=\""+std::to_string(flags)+
            "\"><Vorher>-</Vorher><Angewendet>PG9wdGlvbnMvPg==</Angewendet></R2CP>");
    };
    auto setRate=[&](const std::string& value) {
        write(config,"<options>\r\n\t<Engine><Audio/>\r\n\t\t<Timer\r\n\t\t\tMaxFPS=\""+
            value+"\"\r\n\t\t>\r\n\t\t</Timer></Engine><Game/></options>");
    };
    auto read=[&] { return r2::frameLimit(folder); };
    enable(8);
    verify(read()==0,"no limit with missing user config");
    setRate("60.00");
    bool correctFlags=true;
    for(int flags=0;flags<=16;++flags) {
        enable(flags);
        if(read()!=(flags>=8 && flags<=11 ? 60.0 : 0.0)) correctFlags=false;
    }
    verify(correctFlags,"only Limit60 and its valid combinations opt in");
    enable(10);
    setRate("59.94");
    verify(read()==59.94,"respect lower fractional limit");
    setRate(" 4.8e1 ");
    verify(read()==48,"respect lower limit with whitespace");
    bool rejected=true;
    for(const char* value:{"-1","0","0.1","NaN","Infinity","60,0","60foo","61",""}) {
        setRate(value);
        if(read()!=0) rejected=false;
    }
    verify(rejected,"reject invalid, unbounded and stale limits");
    write(config,"<options><Engine/><Game><Timer MaxFPS='30'/></Game></options>");
    verify(read()==0,"ignore unrelated Timer");
    write(config,"<options><Engine><Timer MaxFPS='30'/><Timer MaxFPS='60'/></Engine></options>");
    verify(read()==0,"ambiguous timer rejected");
    write(config,"<options><Engine><Timer MaxFPS='60'/></Engine>");
    verify(read()==0,"truncated user config rejected");
    write(config,"<!DOCTYPE options><options><Engine><Timer MaxFPS='60'/></Engine></options>");
    verify(read()==0,"no DTD in user config");
    setRate("60.00");
    write(history,"<R2CP v='1' flags='8'/>");
    verify(read()==0,"missing settings snapshot rejected");
    write(history,"<R2CP v='2' flags='8'><Vorher>-</Vorher><Angewendet>QQ==</Angewendet></R2CP>");
    verify(read()==0,"unknown version rejected");
    write(history,"<R2CP v='1' flags='8'><Vorher>-</Vorher><Angewendet>QQ==</Angewendet>");
    verify(read()==0,"truncated snapshot rejected");
    if(!DeleteFileW(history.c_str())) throw std::runtime_error("remove frame opt-in");
    verify(read()==0,"no implicit limit after reset");
    if(!DeleteFileW(config.c_str())) throw std::runtime_error("remove frame config");
}
