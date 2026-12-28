// Socialism Simulator | 中文语言包 1.1.1 | YanSGod
// .NET Framework 4.5+ • No internet access. Only the selected data.win, our original backup and temporary files are written.
using System;
using System.Text;
using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Diagnostics;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Microsoft.Win32;
using System.Reflection;
[assembly: AssemblyTitle("Socialism Simulator 简体中文语言包")]
[assembly: AssemblyProduct("Socialism Simulator • YanSGod")]
[assembly: AssemblyVersion("1.1.1.0")]

internal static class Patch {
    const string BaseHash="29e668822aab6aeefdc1ceae66d6a0a0abf343fc06155c3ae926fb6cd51bf1a1";
    const string LegacyHash="a876f323eb9e1ec1992582c3377ddc2656eca55eac29ac190950e239c61275f4";
    const string PreviousHash="7990e8242c9aa5cd2ffd76fa46e53cc15728961b4a1251256441454e39101b8a";
    // The distributor binds the 1.1.1 fingerprints at build time.
    const string NewHash="0303ae999795272ddced269cdfb20c3fcd512200a3996172d7c508962e9bbfa2";
    const string DeltaHash="7e06fdef57b6a64326dc915809d6ba563a820ce91fc9d7b7bdb243e1a84bcadb";
    const int TargetBytes=318889152;
    public const string Backup="data.win.YanSGod.9507342.bak";
    static string Digest(Stream s) {
        s.Position=0;
        using(var h=SHA256.Create()) return BitConverter.ToString(h.ComputeHash(s)).Replace("-","").ToLowerInvariant();
    }
    static string Hash(string path) {
        if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0) throw new IOException("所选文件是链接，已停止操作。");
        using(var s=File.OpenRead(path))return Digest(s);
    }
    static void ReadAll(Stream input, byte[] buf, int n) {
        int off=0;
        while(off<n) {int read=input.Read(buf,off,n-off); if(read<1)throw new InvalidDataException("数据不完整。");off+=read;}
    }
    static void Build(Stream src, Stream dst) {
        var delta=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"zh-Hans.sspatch");
        if(!File.Exists(delta))throw new IOException("找不到 zh-Hans.sspatch。请完整解压下载的 ZIP，保留文件的相对位置。");
        using(var fd=File.OpenRead(delta)) {
            if(Digest(fd)!=DeltaHash) throw new InvalidDataException("补丁校验失败，请重新下载对应版本的压缩包。");
            fd.Position=0;
            using(var ds=new DeflateStream(fd,CompressionMode.Decompress))
            using(var br=new BinaryReader(ds)) {
                if(Encoding.ASCII.GetString(br.ReadBytes(8))!="SSHANS1\0")throw new InvalidDataException("补丁格式不匹配。");
                var a=new byte[262144];var b=new byte[a.Length];
                for(;;) {
                    int kind=br.ReadByte(); if(kind==255)break;
                    int offset=br.ReadInt32(), bytes=br.ReadInt32();
                    if(kind>2 || offset<0 || bytes<1 || dst.Position+bytes>TargetBytes || (kind!=2 && (long)offset+bytes>src.Length))
                        throw new InvalidDataException("无效的补丁范围。");
                    if(kind!=2)src.Position=offset;
                    while(bytes>0) {
                        int n=Math.Min(bytes,a.Length);
                        ReadAll(kind==2 ? (Stream)ds : src,a,n);
                        if(kind==1) {
                            ReadAll(ds,b,n);
                            for(int j=0;j<n;j++)a[j]^=b[j];
                        }
                        dst.Write(a,0,n);
                        bytes-=n;
                    }
                }
                if(ds.ReadByte()!=-1 || dst.Position!=TargetBytes)throw new InvalidDataException("输出不完整。");
            }
        }
    }
    static void RequireClosed() {
        var list=Process.GetProcessesByName("Socialism Simulator");
        try {if(list.Length!=0)throw new IOException("请先退出游戏，再试一次。");}
        finally {foreach(var process in list)process.Dispose();}
    }
    static bool BackupExists(string path) {
        FileAttributes attrs;
        try {attrs=File.GetAttributes(path);}
        catch(FileNotFoundException) {return false;}
        if((attrs&(FileAttributes.Directory|FileAttributes.ReparsePoint))!=0)
            throw new IOException("备份位置已有目录或链接，已保留原文件并停止操作。");
        return true;
    }
    static void VerifyBackup(string path) {
        if(!BackupExists(path))
            throw new IOException("未找到原版备份 "+Backup+"。请先找回原备份，或在 Steam 恢复匹配的原版。本次未替换游戏文件。");
        if(Hash(path)!=BaseHash)
            throw new IOException("备份与 Build 9507342 原版不符，未替换任何文件。请保留已有备份并检查目录。");
    }
    static void SaveOriginal(string data,string bak) {
        // A second staging file lets File.Move fail without overwriting a
        // backup that appeared after the first check. Never open bak for write.
        string tmp=Path.Combine(Path.GetDirectoryName(data),".sscn-"+Guid.NewGuid().ToString("N")+".tmp");
        bool own=false;
        try {
            using(var src=File.OpenRead(data))
            using(var dst=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write,FileShare.None)) {
                own=true;
                src.CopyTo(dst);
                dst.Flush(true);
            }
            if(Hash(tmp)!=BaseHash)throw new IOException("备份校验未通过，已停止安装。");
            File.Move(tmp,bak);
            own=false;
        } finally {
            if(own && File.Exists(tmp))File.Delete(tmp);
        }
    }
    public static string Run(string folder,string action) {
        if(action!="--install" && action!="--restore" && action!="--check")throw new ArgumentException("参数无效。");
        if(String.IsNullOrWhiteSpace(folder))throw new IOException("请指定游戏文件夹。");
        folder=Path.GetFullPath(folder.Trim().Trim('"'));
        // Serialise installers within this logon session. Never queue a
        // second, possibly stale action against a changed game directory.
        using(var gate=new System.Threading.Mutex(false,@"Local\SSCN_YanSGod_Steam_9507342")) {
            bool acquired=false;
            try {
                try {acquired=gate.WaitOne(0);}
                catch(System.Threading.AbandonedMutexException) {acquired=true;}
                if(!acquired)throw new IOException("另一个安装器正在工作。请稍后重试。");
                return RunLocked(folder,action);
            } finally {
                if(acquired)gate.ReleaseMutex();
            }
        }
    }
    static string RunLocked(string folder,string action) {
        string data=Path.Combine(folder,"data.win"),bak=Path.Combine(folder,Backup);
        if(!File.Exists(data) || !File.Exists(Path.Combine(folder,"Socialism Simulator.exe")))
            throw new IOException("请选择同时包含 Socialism Simulator.exe 和 data.win 的游戏文件夹。");
        bool restore=action=="--restore", readOnly=action=="--check";
        if(!readOnly)RequireClosed();
        string status=Hash(data);
        bool original=status==BaseHash, current=status==NewHash;
        string prior=status==PreviousHash?"v1.1.0":(status==LegacyHash?"v1.0.0":null);
        bool old=prior!=null;
        if(!original && !old && !current)
            throw new IOException("仅支持 Steam Windows Build 9507342 原版和本汉化包 v1.0.0、v1.1.0、v1.1.1。文件不匹配，未作改动。");
        if(restore && original)return "当前已是原版，无需还原。";
        if(!restore && (NewHash.Length!=64 || DeltaHash.Length!=64 || TargetBytes<=0 || NewHash==BaseHash || NewHash==LegacyHash || NewHash==PreviousHash))
            throw new InvalidDataException("本安装器尚未绑定 v1.1.1 补丁，无法安装。");
        bool has=BackupExists(bak);
        if(!original || has)VerifyBackup(bak);
        if(readOnly) {
            if(current)return "已安装简体中文语言包 v1.1.1，原版备份校验通过。";
            if(old)return "已安装 "+prior+"，原版备份校验通过，可直接升级到 v1.1.1。";
            return "原版文件校验通过，可以安装。";
        }
        if(!restore && current)return "已安装 v1.1.1，无需重复安装。";
        // A fresh install is derived from the original data.win only.
        // Upgrade and restore always read a verified 9507342 backup. No
        // delta ever uses an already-localised data.win as its base.
        string sourcePath=original?data:bak;
        string desired=restore?BaseHash:NewHash;
        string temp=Path.Combine(folder,".sscn-"+Guid.NewGuid().ToString("N")+".tmp");
        bool own=false;
        try {
            using(var source=File.OpenRead(sourcePath)) {
                if(Digest(source)!=BaseHash)throw new IOException("原件或备份在操作中发生变化，已停止。");
                source.Position=0;
                using(var dest=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None)) {
                    own=true;
                    if(restore)source.CopyTo(dest);
                    else Build(source,dest);
                    dest.Flush(true);
                }
            }
            if(Hash(temp)!=desired)throw new IOException("新文件校验未通过，未替换游戏文件。");
            if(!has) {
                if(!original || restore)throw new IOException("缺少原版备份，操作已停止。");
                SaveOriginal(data,bak);
            }
            if(!BackupExists(bak))throw new IOException("未找到原版备份，操作已停止。");
            // FileShare.Read denies writes/deletion of the verified backup
            // until the destination has been checked after the atomic swap.
            using(var held=File.OpenRead(bak)) {
                if(Digest(held)!=BaseHash || Hash(data)!=status)
                    throw new IOException("原件或备份在操作中发生变化，已停止。");
                RequireClosed();
                File.Replace(temp,data,null);
                own=false;
                if(Hash(data)!=desired)
                    throw new IOException("替换后校验未通过。请保留原版备份并检查游戏文件。");
            }
            if(restore)return "原版已还原。原版备份和所有存档均已保留。";
            return (old?"已从 "+prior+" 升级至 v1.1.1。":"v1.1.1 安装完成。")+"请从 Steam 启动，在主菜单切换语言。";
        } finally {
            if(own && File.Exists(temp))File.Delete(temp);
        }
    }
    public static string Locate() {
        var roots=new List<string>();
        roots.Add(AppDomain.CurrentDomain.BaseDirectory);
        roots.Add(Environment.CurrentDirectory);
        try {
            string path=(string)Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam","SteamPath",null);
            if(!String.IsNullOrEmpty(path)) {
                roots.Add(path);
                string libraries=Path.Combine(path,@"steamapps\libraryfolders.vdf");
                if(File.Exists(libraries))
                    foreach(var l in File.ReadAllLines(libraries)) {
                        var m=Regex.Match(l,"\"path\"\\s*\"([^\"]+)\"");
                        if(m.Success)roots.Add(m.Groups[1].Value.Replace(@"\\",@"\"));
                    }
            }
        } catch(Exception) {}
        foreach(var root in roots) {
            foreach(var candidate in new string[]{root,Path.Combine(root,@"steamapps\common\Socialism Simulator")}) {
                if(File.Exists(Path.Combine(candidate,"Socialism Simulator.exe")) && File.Exists(Path.Combine(candidate,"data.win")))
                    return Path.GetFullPath(candidate);
            }
        }
        return "";
    }
}

internal sealed class Window : Form {
    readonly Color muted=Color.FromArgb(197,192,166), accent=Color.FromArgb(210,225,120);
    TextBox dir;
    Label status;
    Button choose,install,restore;
    bool busy;
    private Label TextAt(string cap,int x,int y,int w,int h,float points,Color color,FontStyle style) {
        var q=new Label{Text=cap,Location=new Point(x,y),Size=new Size(w,h),ForeColor=color,
            Font=new Font("Microsoft YaHei UI",points,style),UseMnemonic=false,BackColor=Color.Transparent,TextAlign=ContentAlignment.MiddleLeft};
        Controls.Add(q);return q;
    }
    private Button MakeButton(string cap,int x,int y,int w,int h,bool primary) {
        var q=new Button{Text=cap,Location=new Point(x,y),Size=new Size(w,h),FlatStyle=FlatStyle.Flat,
            Cursor=Cursors.Hand,BackColor=primary?accent:Color.FromArgb(45,45,40),ForeColor=primary?BackColor:ForeColor,
            Font=new Font("Microsoft YaHei UI",10,FontStyle.Bold),UseVisualStyleBackColor=false};
        q.FlatAppearance.BorderColor=primary?accent:Color.FromArgb(104,101,84);
        Controls.Add(q);return q;
    }
    public Window() {
        Text="Socialism Simulator  ·  简体中文语言包";ShowIcon=false;
        StartPosition=FormStartPosition.CenterScreen;FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;
        AutoScaleDimensions=new SizeF(96,96);AutoScaleMode=AutoScaleMode.Dpi;
        ClientSize=new Size(624,404);BackColor=Color.FromArgb(23,23,21);ForeColor=Color.FromArgb(248,246,229);
        Controls.Add(new Panel{BackColor=Color.FromArgb(184,57,48),Bounds=new Rectangle(0,0,624,5)});
        TextAt("SOCIALISM SIMULATOR    /    STEAM   9507342",26,20,560,23,9,muted,FontStyle.Bold);
        TextAt("简体中文语言包",23,45,386,50,22,ForeColor,FontStyle.Bold);
        TextAt("社区汉化    v1.1.1    ·    YanSGod",386,54,228,31,10,accent,FontStyle.Regular);
        TextAt("中文、英语、俄语共用存档。安装器不读取或修改存档。",26,97,575,28,10,muted,FontStyle.Regular);
        TextAt("游戏所在文件夹",26,144,540,24,10,ForeColor,FontStyle.Bold);
        dir=new TextBox{Bounds=new Rectangle(30,176,469,33),Font=new Font("Microsoft YaHei UI",11),Text=Patch.Locate(),
          BorderStyle=BorderStyle.FixedSingle,BackColor=Color.FromArgb(245,240,220),ForeColor=Color.Black};
        Controls.Add(dir);
        choose=MakeButton("浏览…",507,174,88,32,false);
        choose.Click+=delegate {
            using(var fd=new OpenFileDialog{Filter="Socialism Simulator|Socialism Simulator.exe|游戏数据|data.win",Title="选择原版游戏文件"}) {
                if(Directory.Exists(dir.Text))fd.InitialDirectory=dir.Text;
                if(fd.ShowDialog(this)==DialogResult.OK)dir.Text=Path.GetDirectoryName(fd.FileName);
            }
        };
        status=TextAt("请退出游戏并核对目录。保留原版备份即可从 v1.0.0 或 v1.1.0 升级。",26,215,570,51,10,muted,FontStyle.Regular);
        dir.TextChanged+=delegate{status.Text="仅支持 Windows 版 Build 9507342。请核对所选目录。";status.ForeColor=muted;};
        install=MakeButton("安装或升级",30,280,276,50,true);
        restore=MakeButton("还原原版",318,280,277,50,false);
        install.Click+=delegate{Run("--install");};restore.Click+=delegate{Run("--restore");};
        TextAt("EN    RU    中文       /       离线安装     ·     修改前后均校验文件",26,351,574,29,9,muted,FontStyle.Regular);
        FormClosing+=delegate(object o, FormClosingEventArgs e){if(busy)e.Cancel=true;};
    }
    async void Run(string action) {
        if(busy)return;
        string path=dir.Text;
        if(String.IsNullOrWhiteSpace(path)){status.Text="请先选择游戏所在的文件夹。";return;}
        string msg=action=="--restore"?"在下列目录还原原版 data.win，保留备份和全部存档。":"在下列目录安装或升级 v1.1.1，保留原版备份。安装器不会修改存档。";
        if(MessageBox.Show(this,msg+"\r\n\r\n"+path+"\r\n\r\n继续吗？",Text,MessageBoxButtons.OKCancel,MessageBoxIcon.Question)!=DialogResult.OK)return;
        busy=true;choose.Enabled=install.Enabled=restore.Enabled=dir.Enabled=false;UseWaitCursor=true;
        status.ForeColor=muted;status.Text="正在校验并处理文件，请稍候…";
        try {
            status.Text=await Task.Run(()=>Patch.Run(path,action));status.ForeColor=accent;
        } catch(Exception e) {
            status.ForeColor=Color.LightSalmon;status.Text="操作未完成，请查看提示。";
            MessageBox.Show(this,e.Message,Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);
        } finally {busy=false;choose.Enabled=install.Enabled=restore.Enabled=dir.Enabled=true;UseWaitCursor=false;}
    }
    [STAThread]
    public static int Main(string[] args) {
        if(args.Length>0) {
            if(args.Length!=2)return 2;
            try {string text=Patch.Run(args[1],args[0]);Console.WriteLine(text);return 0;}
            catch(Exception ex){Console.Error.WriteLine(ex.Message);return 1;}
        }
        Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new Window());return 0;
    }
}
