using System;
using System.IO;
using System.Runtime.InteropServices;

namespace CommunityPatch
{
    // Use the system's folder picker with its address bar, search and shortcuts.
    internal static class GameFolderPicker
    {
        const uint PickFolders=0x20, FileSystem=0x40, Exists=0x800, NoHistory=0x02000000;
        const int Cancelled=unchecked((int)0x800704C7);
        [ComImport,Guid("DC1C5A9C-E88A-4DDE-A5A1-60F82A20AEF7")]
        class OpenDialog {}
        [ComImport,InterfaceType(ComInterfaceType.InterfaceIsIUnknown),Guid("43826D1E-E718-42EE-BC55-A1E261C37BFE")]
        interface IShellItem
        {
            void BindToHandler();
            void GetParent();
            void GetDisplayName(uint kind,[MarshalAs(UnmanagedType.LPWStr)]out string name);
        }
        [ComImport,InterfaceType(ComInterfaceType.InterfaceIsIUnknown),Guid("D57C7288-D4AD-4768-BE02-9D969532D960")]
        interface IFileOpenDialog
        {
            [PreserveSig] int Show(IntPtr owner);
            void SetFileTypes();
            void SetFileTypeIndex();
            void GetFileTypeIndex();
            void Advise();
            void Unadvise();
            void SetOptions(uint flags);
            void GetOptions(out uint flags);
            void SetDefaultFolder(IShellItem item);
            void SetFolder(IShellItem item);
            void GetFolder();
            void GetCurrentSelection();
            void SetFileName();
            void GetFileName();
            void SetTitle([MarshalAs(UnmanagedType.LPWStr)] string name);
            void SetOkButtonLabel([MarshalAs(UnmanagedType.LPWStr)] string label);
            void SetFileNameLabel();
            void GetResult(out IShellItem result);
        }
        [DllImport("shell32.dll",CharSet=CharSet.Unicode,ExactSpelling=true,PreserveSig=false)]
        static extern void SHCreateItemFromParsingName(string path,IntPtr binding,ref Guid iid,out IShellItem item);

        internal static string Select(IntPtr owner,string current)
        {
            var dialog=(IFileOpenDialog)new OpenDialog();
            IShellItem initial=null,selected=null;
            try
            {
                uint flags;
                dialog.GetOptions(out flags);
                dialog.SetOptions(flags|PickFolders|FileSystem|Exists|NoHistory);
                dialog.SetTitle("Spielordner von Risen 2 wählen");
                dialog.SetOkButtonLabel("Spielordner auswählen");
                if(!String.IsNullOrEmpty(current) && Directory.Exists(current))
                {
                    var id=typeof(IShellItem).GUID;
                    try {
                        SHCreateItemFromParsingName(current,IntPtr.Zero,ref id,out initial);
                        dialog.SetFolder(initial);
                    }
                    catch(COMException) {} // The library might just have been disconnected.
                }
                int hr=dialog.Show(owner);
                if(hr==Cancelled)return null;
                Marshal.ThrowExceptionForHR(hr);
                dialog.GetResult(out selected);
                string folder;
                selected.GetDisplayName(0x80058000,out folder);
                return folder;
            }
            finally
            {
                if(selected!=null)Marshal.ReleaseComObject(selected);
                if(initial!=null)Marshal.ReleaseComObject(initial);
                Marshal.ReleaseComObject(dialog);
            }
        }
    }
}
