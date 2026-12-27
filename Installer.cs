// Socialism Simulator | 中文语言包 1.0.0 | YanSGod
// .NET Framework 4.5+ • No internet access. Only the selected data.win, our backup and a temporary file are written.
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
[assembly: AssemblyVersion("1.0.0.0")]

internal static class Patch {
    const string BaseHash="29e668822aab6aeefdc1ceae66d6a0a0abf343fc06155c3ae926fb6cd51bf1a1";
    const string NewHash="a876f323eb9e1ec1992582c3377ddc2656eca55eac29ac190950e239c61275f4";
    const string DeltaHash="79f98f1e0c34de5ed0f2e22a4569a8d73b54ab6aa8d5c34bae10293aca948dfa";
    const int TargetBytes=318787648;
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
    public static string Run(string folder,string action) {
        if(action!="--install" && action!="--restore" && action!="--check")throw new ArgumentException("参数无效。");
        if(String.IsNullOrWhiteSpace(folder))throw new IOException("请指定游戏文件夹。");
        folder=Path.GetFullPath(folder.Trim().Trim('"'));
        string data=Path.Combine(folder,"data.win"),bak=Path.Combine(folder,Backup);
        if(!File.Exists(data) || !File.Exists(Path.Combine(folder,"Socialism Simulator.exe")))
            throw new IOException("请选择同时包含 Socialism Simulator.exe 和 data.win 的游戏文件夹。");
        if(action!="--check" && Process.GetProcessesByName("Socialism Simulator").Length!=0)
            throw new IOException("请先退出游戏，再试一次。");
        var status=Hash(data);
        if(status!=BaseHash && status!=NewHash)
            throw new IOException("版本不匹配或已有其他修改。仅支持 Steam Windows 版 Build 9507342，未改动文件。");
        bool restore=action=="--restore", installed=status==NewHash;
        if(action=="--check")return installed?"识别到简体中文语言包 1.0.0。":"原版文件校验通过，可以安装。";
        if(restore!=installed)return installed?"已安装此版本，无需重复安装。":"当前已是原版，无需还原。";
        bool has=File.Exists(bak);
        if(has && Hash(bak)!=BaseHash)throw new IOException("已有备份与原版不符。为保护现有文件，操作已停止。");
        if(restore) {
            if(!has)throw new IOException("找不到对应的原版备份。请使用 Steam 验证游戏文件完整性。");
            if(Hash(data)!=NewHash)throw new IOException("游戏文件在操作中发生变化，已停止。");
            File.Replace(bak,data,null);
            if(Hash(data)!=BaseHash)throw new IOException("还原后校验未通过，请用 Steam 验证游戏文件。");
            return "原版已还原。中文存档仍保留在原处。";
        }
        string temp=Path.Combine(folder,".sscn-"+Guid.NewGuid().ToString("N")+".tmp");
        bool own=false;
        try {
            using(var source=File.OpenRead(data))
            using(var dest=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None)) {
                own=true;
                Build(source,dest);
                dest.Flush(true);
            }
            if(Hash(temp)!=NewHash)throw new IOException("新文件校验未通过，已取消安装。");
            if(Hash(data)!=BaseHash || File.Exists(bak)!=has || (has && Hash(bak)!=BaseHash))
                throw new IOException("原件或备份在操作中发生变化，已停止。");
            File.Replace(temp,data,has ? null : bak);
            own=false;
            if(Hash(data)!=NewHash || Hash(bak)!=BaseHash)
                throw new IOException("安装后校验未通过，请保留备份，并在 Steam 验证文件。");
            return "安装完成。请从 Steam 启动，在主菜单右上方选择「中文」。";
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
        TextAt("社区汉化    v1.0.0    ·    YanSGod",386,54,228,31,10,accent,FontStyle.Regular);
        TextAt("保留英文和俄文。中文使用独立存档，请开始新游戏。",26,97,575,28,10,muted,FontStyle.Regular);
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
        status=TextAt("请退出游戏并核对目录。安装时会在游戏目录备份原版 data.win。",26,215,570,51,10,muted,FontStyle.Regular);
        dir.TextChanged+=delegate{status.Text="仅支持 Windows 版 Build 9507342。请核对所选目录。";status.ForeColor=muted;};
        install=MakeButton("安装汉化",30,280,276,50,true);
        restore=MakeButton("还原原版",318,280,277,50,false);
        install.Click+=delegate{Run("--install");};restore.Click+=delegate{Run("--restore");};
        TextAt("EN    RU    中文       /       离线安装     ·     修改前后均校验文件",26,351,574,29,9,muted,FontStyle.Regular);
        FormClosing+=delegate(object o, FormClosingEventArgs e){if(busy)e.Cancel=true;};
    }
    async void Run(string action) {
        if(busy)return;
        string path=dir.Text;
        if(String.IsNullOrWhiteSpace(path)){status.Text="请先选择游戏所在的文件夹。";return;}
        string msg=action=="--restore"?"将备份的原版 data.win 放回下列目录，保留存档。":"在下列目录备份并更新 data.win，保留原版存档。";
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
