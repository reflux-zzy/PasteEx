// PasteEx TXT attachment mode, GPL-3.0
using System;
using System.IO;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Threading;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using PasteEx.Forms.Hotkey;

static class Native {
 [DllImport("user32.dll", SetLastError=true)] public static extern bool RegisterHotKey(IntPtr h,int id,uint flags,uint key);
 [DllImport("user32.dll")] public static extern bool UnregisterHotKey(IntPtr h,int id);
 [DllImport("user32.dll")] public static extern uint GetClipboardSequenceNumber();
}
sealed class Watch : NativeWindow, IDisposable {
 [DllImport("user32.dll")] static extern bool AddClipboardFormatListener(IntPtr h);
 [DllImport("user32.dll")] static extern bool RemoveClipboardFormatListener(IntPtr h);
 readonly System.Windows.Forms.Timer timer=new System.Windows.Forms.Timer{Interval=120};
 public Watch(Action action){
   CreateHandle(new CreateParams());
   timer.Tick+=delegate{timer.Stop();action();};
   if(!AddClipboardFormatListener(Handle))throw new InvalidOperationException("无法注册剪贴板监听");
 }
 protected override void WndProc(ref Message m){
   if(m.Msg==0x31D){timer.Stop();timer.Start();}
   base.WndProc(ref m);
 }
 public void Dispose(){RemoveClipboardFormatListener(Handle);timer.Dispose();DestroyHandle();}
}
sealed class PaperMenu : ToolStripProfessionalRenderer {
 static Color ink=Color.FromArgb(35,49,72), blue=Color.FromArgb(20,88,210);
 public PaperMenu(){RoundedEdges=false;}
 public static void Style(ToolStripDropDownMenu menu){
   if(SystemInformation.HighContrast)return;
   menu.Font=new Font("Microsoft YaHei UI",10f);
   menu.BackColor=Color.White;
   menu.Renderer=new PaperMenu();
   menu.Padding=new Padding(3,5,3,5);
   menu.ShowImageMargin=true;
   foreach(ToolStripItem i in menu.Items){
     if(i is ToolStripSeparator)continue;
     i.Padding=new Padding(6,7,10,7);
     i.ForeColor=ink;
   }
 }
 public static Bitmap Glyph(int code){
   var b=new Bitmap(32,32);
   using(var g=Graphics.FromImage(b))
   using(var font=new Font("Segoe MDL2 Assets",26,GraphicsUnit.Pixel))
   using(var brush=new SolidBrush(blue))
   using(var format=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center}){
     g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
     g.DrawString(Char.ConvertFromUtf32(code),font,brush,new RectangleF(0,0,32,32),format);
   }
   return b;
 }
 protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e){e.Graphics.Clear(Color.White);}
 protected override void OnRenderImageMargin(ToolStripRenderEventArgs e){}
 protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e){
   using(var pen=new Pen(Color.FromArgb(213,220,230)))e.Graphics.DrawRectangle(pen,0,0,e.ToolStrip.Width-1,e.ToolStrip.Height-1);
 }
 protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e){
   using(var pen=new Pen(Color.FromArgb(230,234,241)))e.Graphics.DrawLine(pen,10,3,e.Item.Width-10,3);
 }
 protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e){
   if(!e.Item.Selected)return;
   using(var b=new SolidBrush(Color.FromArgb(232,242,255)))e.Graphics.FillRectangle(b,2,0,e.Item.Width-4,e.Item.Height);
 }
 protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e){
   e.TextColor=e.Item.Selected?blue:(e.Text==e.Item.Text?ink:Color.FromArgb(101,118,144));
   base.OnRenderItemText(e);
 }
}
static class App {
 static string config=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"threshold.txt");
 static int limit=2000;
 static uint ignored=Native.GetClipboardSequenceNumber();
 static string last;
 static bool Eligible(string text,int n){
   if(n<=0 || String.IsNullOrEmpty(text))return false;
   int count=0;
   for(int i=0;i<text.Length;i++){
     if(Char.IsSurrogatePair(text,i))i++;
     if(++count>n)return true;
   }
   return false;
 }
 static bool SafeFormat(IDataObject data){
   if(data==null || !data.GetDataPresent(DataFormats.UnicodeText))return false;
   foreach(string f in new[]{DataFormats.FileDrop,DataFormats.Bitmap,"PNG","ExcludeClipboardContentFromMonitorProcessing","CanIncludeInClipboardHistory","CanUploadToCloudClipboard","Clipboard Viewer Ignore","application/x-kde-passwordManagerHint"})
     if(data.GetDataPresent(f,false))return false;
   return true;
 }
 static void Restore(){
   try{
    if(last==null || !Clipboard.ContainsFileDropList() || !Clipboard.GetFileDropList().Contains(last)){Tip("请先复制为 TXT 附件。");return;}
    var seq=Native.GetClipboardSequenceNumber();
    var text=File.ReadAllText(last);
    if(seq!=Native.GetClipboardSequenceNumber())return;
    Clipboard.SetText(text);
    ignored=Native.GetClipboardSequenceNumber();
    Tip("已恢复纯文本，原文件仍保留。");
   }catch(Exception e){Tip(e.Message);}
 }
 static string folder=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"temp");
 static NotifyIcon tray;
 static void Tip(string text){tray.ShowBalloonTip(1800,"PasteEx TXT",text,ToolTipIcon.Info);}
 static string Save(string text){
   if(String.IsNullOrEmpty(text))throw new InvalidOperationException("请先复制文字。");
   Directory.CreateDirectory(folder);
   var path=Path.Combine(folder,"Text_"+DateTime.Now.ToString("yyyyMMdd_HHmmss_fff")+"_"+Guid.NewGuid().ToString("N").Substring(0,6)+".txt");
   using(var f=new FileStream(path,FileMode.CreateNew,FileAccess.Write))
   using(var w=new StreamWriter(f,new UTF8Encoding(true,true))) w.Write(text);
   return path;
 }
 static DataObject Attachment(string path){
   var data=new DataObject();
   data.SetData(DataFormats.FileDrop,false,new string[]{path});
   return data;
 }
 static void ConvertText(bool auto=false){
   try{
     var seq=Native.GetClipboardSequenceNumber();
     if(auto && (limit==0 || seq==ignored || !SafeFormat(Clipboard.GetDataObject())))return;
     var text=Clipboard.GetText(TextDataFormat.UnicodeText);
     if(auto && !Eligible(text,limit))return;
     if(Native.GetClipboardSequenceNumber()!=seq){Tip("剪贴板已变化，请重试。");return;}
     var path=Save(text);
     if(Native.GetClipboardSequenceNumber()!=seq){Tip("文件已保存，剪贴板有新内容，未替换。");return;}
     Clipboard.SetDataObject(Attachment(path),true,2,40);
     last=path; ignored=Native.GetClipboardSequenceNumber(); Tip("TXT 已复制，按 Ctrl+V 粘贴附件。");
   }catch(Exception e){Tip(e.Message);}
 }
 static int Test(){
   var text=String.Concat(System.Linq.Enumerable.Repeat("中文 English 😀\r\n",50000));
   var test=new DataObject(); test.SetText(text,TextDataFormat.UnicodeText);
   if(!SafeFormat(test)||Eligible(new string('中',2000),2000)||!Eligible(new string('中',2001),2000)||Eligible("😀",1)||Eligible(text,0))return 2;
   test.SetData("ExcludeClipboardContentFromMonitorProcessing",false,"1");
   if(SafeFormat(test))return 3;
   string a=Save(text), b=Save(text);
   try{
     var files=(string[])Attachment(a).GetData(DataFormats.FileDrop);
     return !SafeFormat(Attachment(a)) && files.Length==1 && files[0]==a && a!=b && File.ReadAllText(a)==text ? 0:1;
   }finally{File.Delete(a);File.Delete(b);}
 }
 [STAThread] static int Main(string[] args){
   if(args.Length>0 && args[0]=="--test")return Test();
   bool first;
   using(var gate=new Mutex(true,@"Local\PasteExTxt_Entertainment",out first)){
    if(!first)return 0;
    Application.EnableVisualStyles();
    using(var hook=new HotkeyHook())
    using(tray=new NotifyIcon()){
     try{
            var mods=ModifierKeys.Control|ModifierKeys.Alt|(ModifierKeys)0x4000;
      string shortcut="Ctrl+Alt+J";
      try{hook.RegisterHotKey(mods,Keys.J);}
      catch(InvalidOperationException){shortcut="Ctrl+Alt+X";hook.RegisterHotKey(mods,Keys.X);}
      hook.KeyPressed+=delegate{ConvertText();};
      tray.Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
      tray.Text="PasteEx TXT · "+shortcut;
      var menu=new ContextMenuStrip();
      var copy=new ToolStripMenuItem("复制为 TXT 附件",PaperMenu.Glyph(0xE8C8),delegate{ConvertText();}); copy.ShortcutKeyDisplayString=shortcut; menu.Items.Add(copy);
      menu.Items.Add("还原为纯文本",PaperMenu.Glyph(0xE7A7),delegate{Restore();}); menu.Items.Add(new ToolStripSeparator());
      int saved;
      if(File.Exists(config) && int.TryParse(File.ReadAllText(config),out saved) && saved>=0)limit=saved;
      var options=new ToolStripMenuItem("自动转换");
      options.Image=PaperMenu.Glyph(0xE713);menu.Items.Add(options);
      Action refresh=delegate{
        options.Text=limit==0?"自动转换 · 已暂停":"自动转换 · 超过 "+limit+" 字符";
        foreach(ToolStripMenuItem item in options.DropDownItems)item.Checked=(int)item.Tag==limit;
        tray.Text="PasteEx TXT · "+shortcut+" · "+(limit==0?"手动":"> "+limit);
      };
      foreach(int size in new[]{0,500,1000,2000,4000,8000}){
        var item=new ToolStripMenuItem(size==0?"暂停，仅手动":"超过 "+size+" 字符"){Tag=size};
        item.Click+=delegate(object sender,EventArgs e){
          try{
            int value=(int)((ToolStripMenuItem)sender).Tag;
            File.WriteAllText(config,value.ToString());
            limit=value;ignored=Native.GetClipboardSequenceNumber();refresh();
          }catch(Exception ex){Tip(ex.Message);}
        };
        options.DropDownItems.Add(item);
      }
      refresh();
      const string runKey=@"Software\Microsoft\Windows\CurrentVersion\Run";
      const string entry="PasteExTxt";
      string command="\""+Application.ExecutablePath+"\"";
      var login=new ToolStripMenuItem("登录时启动");
      Action sync=delegate{
        try{
          using(var key=Microsoft.Win32.Registry.CurrentUser.OpenSubKey(runKey)){
            login.Checked=key!=null && String.Equals(key.GetValue(entry) as string,command,StringComparison.OrdinalIgnoreCase);
          }
        }catch(Exception){login.Enabled=false;}
      };
      login.Click+=delegate{
        try{
          using(var key=Microsoft.Win32.Registry.CurrentUser.CreateSubKey(runKey)){
            var value=key.GetValue(entry);
            if(value!=null && !String.Equals(value as string,command,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("已有同名启动项，未更改。");
            if(login.Checked)key.DeleteValue(entry,false);else key.SetValue(entry,command);
          }
          sync();
          Tip(login.Checked?"登录时将自动启动":"已关闭登录时启动");
        }catch(Exception ex){Tip(ex.Message);}
      };
      menu.Opening+=delegate{sync();};
      sync();
      menu.Items.Add(login);
      menu.Items.Add("打开附件文件夹",PaperMenu.Glyph(0xE8B7),delegate{try{Directory.CreateDirectory(folder);Process.Start("explorer.exe","\""+folder+"\"");}catch(Exception e){Tip(e.Message);}});
      menu.Items.Add(new ToolStripSeparator());menu.Items.Add("退出",PaperMenu.Glyph(0xE7E8),delegate{Application.Exit();});
      PaperMenu.Style(menu);
      PaperMenu.Style((ToolStripDropDownMenu)options.DropDown);
      tray.ContextMenuStrip=menu;
      tray.Visible=true;
      ignored=Native.GetClipboardSequenceNumber();
      using(var watch=new Watch(delegate{ConvertText(true);})){
      File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"status.log"),shortcut+" limit="+limit+" listener=on");
      Tip(options.Text+"。手动转换按 "+shortcut+"。");
      Application.Run();}
     }catch(Exception e){File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"status.log"),e.ToString());return 1;}
     finally{tray.Visible=false;}
    }
   }
   return 0;
 }
}



