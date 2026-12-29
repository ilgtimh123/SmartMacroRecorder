using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Serialization;

namespace SmartMacro {
public class Step {
 public long Ms; public string Kind; public int X,Y,Code; public string Expected=""; public byte[] Template;
 public Step() {}
 public Step(long ms,string kind,int x,int y,int code){Ms=ms;Kind=kind;X=x;Y=y;Code=code;}
}
public class Macro {
 public int Version=2, Width, Height, OriginX, OriginY; public bool Desktop; public string Layout=""; public string Process=""; public List<Step> Steps=new List<Step>();
 public void Validate(){
  if((Version!=1&&Version!=2)||Desktop&&Version!=2||Width<1||Height<1||Width>20000||Height>20000||String.IsNullOrWhiteSpace(Process)||Steps==null||Steps.Count<1||Steps.Count>100000)throw new InvalidDataException("Kịch bản không hợp lệ.");
  long prev=0; var keys=new HashSet<int>();var buttons=new HashSet<int>();
  foreach(var s in Steps){
   if(s==null||s.Ms<prev||s.Ms>3600000)throw new InvalidDataException("Thời gian không hợp lệ.");prev=s.Ms;
   if(s.Expected!=null&&s.Expected.Length>128)throw new InvalidDataException("Tên ứng dụng không hợp lệ.");
   if(s.Kind=="image") {if(!Desktop||buttons.Count>0||keys.Count>0)throw new InvalidDataException("Bước ảnh cần desktop và không giữ phím.");using(var image=Vision.Decode(s.Template)){} continue;}
   if(s.Kind=="kd"||s.Kind=="ku"){
    if(s.Code<1||s.Code>255||(!Desktop&&(s.Code==0x5B||s.Code==0x5C))||s.Code==0x7A)throw new InvalidDataException("Phím không hỗ trợ.");
    if(s.Kind=="kd"){if(!keys.Add(s.Code))throw new InvalidDataException("Phím bị lặp.");}else if(!keys.Remove(s.Code))throw new InvalidDataException("Thiếu phím nhấn.");
   }else{
    if(s.X<0||s.Y<0||s.X>=Width||s.Y>=Height)throw new InvalidDataException("Tọa độ nằm ngoài cửa sổ.");
    if(s.Kind=="md"||s.Kind=="mu"){
     if(s.Code<1||s.Code>3)throw new InvalidDataException("Nút chuột không hỗ trợ.");
     if(s.Kind=="md"){if(!buttons.Add(s.Code))throw new InvalidDataException("Nút chuột bị lặp.");}else if(!buttons.Remove(s.Code))throw new InvalidDataException("Thiếu lần nhấn chuột.");
    }else if(s.Kind=="wheel"){if(s.Code==0||Math.Abs((long)s.Code)>12000)throw new InvalidDataException("Cuộn không hợp lệ.");}
    else if(s.Kind!="move")throw new InvalidDataException("Thao tác không hỗ trợ.");
   }
  }
  if(keys.Count>0||buttons.Count>0)throw new InvalidDataException("Có phím/nút chưa nhả.");
 }
 public void Save(string path){Validate();using(var f=File.Create(path)){new XmlSerializer(typeof(Macro)).Serialize(f,this);}}
 public static Macro Load(string path){
  if(new FileInfo(path).Length>24000000)throw new InvalidDataException("Tệp quá lớn.");
  using(var r=XmlReader.Create(path,new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=24000000})){
   var m=(Macro)new XmlSerializer(typeof(Macro)).Deserialize(r);m.Validate();return m;}
 }
}
internal static class N {
 public delegate IntPtr Hook(int n,IntPtr w,IntPtr l);
 public delegate bool EnumProc(IntPtr h,IntPtr l);
 [StructLayout(LayoutKind.Sequential)]public struct POINT {public int X,Y;}
 [StructLayout(LayoutKind.Sequential)]public struct RECT {public int L,T,R,B;}
 [StructLayout(LayoutKind.Sequential)]public struct Mouse {public POINT P;public uint Data,Flags,Time;public UIntPtr Extra;}
 [StructLayout(LayoutKind.Sequential)]public struct Key {public uint Vk,Scan,Flags,Time;public UIntPtr Extra;}
 [StructLayout(LayoutKind.Sequential)]public struct GUITHREADINFO {public int cbSize;public uint flags;public IntPtr active,focus,capture,menu,move,caret;public RECT rect;}
 [StructLayout(LayoutKind.Sequential)]public struct MI {public int dx,dy;public uint data,flags,time;public UIntPtr extra;}
 [StructLayout(LayoutKind.Sequential)]public struct KI {public ushort vk,scan;public uint flags,time;public UIntPtr extra;}
 [StructLayout(LayoutKind.Explicit)]public struct U {[FieldOffset(0)]public MI m;[FieldOffset(0)]public KI k;}
 [StructLayout(LayoutKind.Sequential)]public struct INPUT {public uint type;public U u;}
 [DllImport("user32.dll")]public static extern bool SetProcessDPIAware();
 [DllImport("user32.dll",SetLastError=true)]public static extern IntPtr SetWindowsHookEx(int id,Hook cb,IntPtr module,uint thread);
 [DllImport("user32.dll")]public static extern bool UnhookWindowsHookEx(IntPtr h);
 [DllImport("user32.dll")]public static extern IntPtr CallNextHookEx(IntPtr h,int n,IntPtr w,IntPtr l);
 [DllImport("kernel32.dll",CharSet=CharSet.Auto)]public static extern IntPtr GetModuleHandle(string name);
 [DllImport("user32.dll")]public static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")]public static extern bool GetWindowRect(IntPtr h,out RECT r);
 [DllImport("user32.dll")]public static extern IntPtr WindowFromPoint(POINT p);
 [DllImport("user32.dll")]public static extern IntPtr GetAncestor(IntPtr h,uint flags);
 [DllImport("user32.dll")]public static extern bool IsWindowVisible(IntPtr h);
 [DllImport("user32.dll")]public static extern bool IsWindow(IntPtr h);
 [DllImport("user32.dll")]public static extern bool EnumWindows(EnumProc cb,IntPtr l);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]public static extern int GetWindowText(IntPtr h,System.Text.StringBuilder s,int n);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]public static extern int GetClassName(IntPtr h,System.Text.StringBuilder s,int n);
 [DllImport("user32.dll")]public static extern uint GetWindowThreadProcessId(IntPtr h,out uint pid);
 [DllImport("user32.dll")]public static extern bool GetGUIThreadInfo(uint id,ref GUITHREADINFO info);
 [DllImport("user32.dll")]public static extern int GetWindowLong(IntPtr h,int index);
 [DllImport("user32.dll")]public static extern bool SetCursorPos(int x,int y);
 [DllImport("user32.dll",SetLastError=true)]public static extern uint SendInput(uint n,INPUT[] a,int size);
 [DllImport("user32.dll",SetLastError=true)]public static extern bool RegisterHotKey(IntPtr h,int id,uint mods,uint key);
 [DllImport("user32.dll")]public static extern bool UnregisterHotKey(IntPtr h,int id);
 public static bool InputMouse(uint flags,int data){var i=new INPUT();i.type=0;i.u.m.flags=flags;i.u.m.data=unchecked((uint)data);return SendInput(1,new[]{i},Marshal.SizeOf(typeof(INPUT)))==1;}
 public static bool InputKey(int vk,bool up){var i=new INPUT();i.type=1;i.u.k.vk=(ushort)vk;i.u.k.flags=up?2u:0u;if(new[]{0x21,0x22,0x23,0x24,0x25,0x26,0x27,0x28,0x2D,0x2E,0xA3,0xA5,0x6F}.Length>0&&Array.IndexOf(new[]{0x21,0x22,0x23,0x24,0x25,0x26,0x27,0x28,0x2D,0x2E,0xA3,0xA5,0x6F},vk)>=0)i.u.k.flags|=1;return SendInput(1,new[]{i},Marshal.SizeOf(typeof(INPUT)))==1;}
 public static bool PasswordField(IntPtr target){uint pid;uint thread=GetWindowThreadProcessId(target,out pid);var i=new GUITHREADINFO();i.cbSize=Marshal.SizeOf(typeof(GUITHREADINFO));if(!GetGUIThreadInfo(thread,ref i)||i.focus==IntPtr.Zero)return true;var s=new System.Text.StringBuilder(100);GetClassName(i.focus,s,100);return (s.ToString().IndexOf("edit",StringComparison.OrdinalIgnoreCase)>=0)&&(GetWindowLong(i.focus,-16)&0x20)!=0;}
}
internal static class Vision {
 public static Bitmap Decode(byte[] data){if(data==null||data.Length<20||data.Length>262144||data[0]!=137||data[1]!=80||data[2]!=78||data[3]!=71)throw new InvalidDataException("Ảnh mẫu phải là PNG nhỏ.");int w=(data[16]<<24)|(data[17]<<16)|(data[18]<<8)|data[19],h=(data[20]<<24)|(data[21]<<16)|(data[22]<<8)|data[23];if(w<12||h<12||w>160||h>160)throw new InvalidDataException("Ảnh mẫu phải từ 12 đến 160 px mỗi chiều.");using(var ms=new MemoryStream(data))using(var im=Image.FromStream(ms,true,true))return new Bitmap(im);}
 static int[] Pixels(Bitmap source){using(var b=new Bitmap(source.Width,source.Height,PixelFormat.Format32bppArgb)){using(var g=Graphics.FromImage(b))g.DrawImageUnscaled(source,0,0);var data=b.LockBits(new Rectangle(0,0,b.Width,b.Height),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);try{var pixels=new int[b.Width*b.Height];for(int y=0;y<b.Height;y++)Marshal.Copy(IntPtr.Add(data.Scan0,y*data.Stride),pixels,y*b.Width,b.Width);return pixels;}finally{b.UnlockBits(data);}}}
 static bool Near(int a,int b){return Math.Abs((a&255)-(b&255))<=12&&Math.Abs(((a>>8)&255)-((b>>8)&255))<=12&&Math.Abs(((a>>16)&255)-((b>>16)&255))<=12;}
 public static Point? FindUnique(Bitmap scene,Bitmap needle){int sw=scene.Width,sh=scene.Height,w=needle.Width,h=needle.Height;if(w>sw||h>sh||sw*(long)sh>12000000)return null;int[] a=Pixels(scene),b=Pixels(needle);int anchor=(h/2)*w+w/2; Point? result=null;int distinct=0;for(int i=1;i<b.Length;i++)if(!Near(b[0],b[i])){distinct++;if(distinct>8)break;}if(distinct<=8)return null;for(int y=0;y<=sh-h;y++)for(int x=0;x<=sw-w;x++){int p=y*sw+x;if(!Near(a[p],b[0])||!Near(a[p+(h/2)*sw+w/2],b[anchor])||!Near(a[p+(h-1)*sw+w-1],b[b.Length-1]))continue;bool ok=true;for(int j=0;j<h&&ok;j+=Math.Max(1,h/8))for(int i=0;i<w;i+=Math.Max(1,w/8))if(!Near(a[p+j*sw+i],b[j*w+i])){ok=false;break;}if(!ok)continue;for(int j=0;j<h&&ok;j++)for(int i=0;i<w;i++)if(!Near(a[p+j*sw+i],b[j*w+i])){ok=false;break;}if(!ok)continue;var found=new Point(x+w/2,y+h/2);if(result.HasValue&&(Math.Abs(result.Value.X-found.X)>2||Math.Abs(result.Value.Y-found.Y)>2))return null;if(!result.HasValue)result=found;}return result;}
 public static Point? OnDesktop(byte[] bytes,Rectangle r){using(var needle=Decode(bytes))using(var scene=new Bitmap(r.Width,r.Height)){using(var g=Graphics.FromImage(scene))g.CopyFromScreen(r.Location,Point.Empty,r.Size);var p=FindUnique(scene,needle);return p.HasValue?new Point(p.Value.X+r.X,p.Value.Y+r.Y):(Point?)null;}}
}
public class Target {
 public IntPtr H;public string Title,Process;public uint Pid;
 public bool Desktop;public override string ToString(){return Desktop?"TOÀN DESKTOP — mọi cửa sổ":""+Process+"  |  "+Title;}
}
public class MainForm:Form {
 readonly ComboBox targets=new ComboBox();readonly CheckBox keyboard=new CheckBox(),infinite=new CheckBox();
 readonly NumericUpDown repeats=new NumericUpDown(),speed=new NumericUpDown();
 readonly Label status=new Label(),details=new Label();readonly ListView list=new ListView();
 readonly Timer timer=new Timer();readonly Stopwatch clock=new Stopwatch();
 readonly Button record=new Button(),play=new Button(),stop=new Button(),save=new Button(),open=new Button(),refresh=new Button(),demo=new Button(),image=new Button(),remove=new Button();
 readonly HashSet<int> heldKeys=new HashSet<int>(),heldButtons=new HashSet<int>();
 Macro macro;Target target;N.Hook mouseProc,keyProc;IntPtr mh,kh;int mode=0,index,cycle,loopCount;double rate;bool keyEnabled,hotkey;long lastMove;int lastX,lastY;bool forever;long blockedSince=-1,pausedMs=0,nextCheck=0;
 public MainForm(){
  Text="Smart Macro Recorder  |  V2.0";Size=new Size(1100,680);MinimumSize=new Size(1030,560);StartPosition=FormStartPosition.CenterScreen;BackColor=Color.FromArgb(244,247,251);Font=new Font("Segoe UI",10);
  var root=new TableLayoutPanel{Dock=DockStyle.Fill,Padding=new Padding(18),ColumnCount=1,RowCount=7};root.RowStyles.Add(new RowStyle(SizeType.Absolute,54));root.RowStyles.Add(new RowStyle(SizeType.Absolute,55));root.RowStyles.Add(new RowStyle(SizeType.Absolute,50));root.RowStyles.Add(new RowStyle(SizeType.Absolute,50));root.RowStyles.Add(new RowStyle(SizeType.Percent,100));root.RowStyles.Add(new RowStyle(SizeType.Absolute,36));root.RowStyles.Add(new RowStyle(SizeType.Absolute,56));Controls.Add(root);
  var head=new Label{Text="Smart Macro Recorder",Font=new Font("Segoe UI",22,FontStyle.Bold),ForeColor=Color.FromArgb(22,40,68),Dock=DockStyle.Fill};root.Controls.Add(head,0,0);
  var targetRow=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=3};targetRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));targetRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,120));targetRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,135));
  targets.DropDownStyle=ComboBoxStyle.DropDownList;targets.Dock=DockStyle.Fill;targets.AccessibleName="Cửa sổ đích";targetRow.Controls.Add(targets);Btn(refresh,"Làm mới",delegate{RefreshTargets();});targetRow.Controls.Add(refresh);Btn(demo,"Mở cửa sổ thử",delegate{Program.Demo();RefreshTargets();});targetRow.Controls.Add(demo);root.Controls.Add(targetRow,0,1);
  var opt=new FlowLayoutPanel{Dock=DockStyle.Fill,WrapContents=false};keyboard.Text="Ghi bàn phím (không nhập mật khẩu)";keyboard.AutoSize=true;keyboard.Margin=new Padding(0,10,16,0);opt.Controls.Add(keyboard);opt.Controls.Add(new Label{Text="Lặp",AutoSize=true,Margin=new Padding(0,12,5,0)});repeats.Minimum=1;repeats.Maximum=10000;repeats.Value=1;repeats.Width=75;repeats.Margin=new Padding(0,7,12,0);opt.Controls.Add(repeats);infinite.Text="Vô hạn";infinite.AutoSize=true;infinite.Margin=new Padding(0,10,12,0);opt.Controls.Add(infinite);opt.Controls.Add(new Label{Text="Tốc độ ×",AutoSize=true,Margin=new Padding(0,12,5,0)});speed.Minimum=.25m;speed.Maximum=4;speed.DecimalPlaces=2;speed.Increment=.25m;speed.Value=1;speed.Width=70;speed.Margin=new Padding(0,7,0,0);opt.Controls.Add(speed);root.Controls.Add(opt,0,2);
  var actions=new FlowLayoutPanel{Dock=DockStyle.Fill};Btn(record,"● Ghi mới",delegate{Arm(true);});record.BackColor=Color.FromArgb(182,45,58);record.ForeColor=Color.White;Btn(play,"▶ Phát",delegate{Arm(false);});play.BackColor=Color.FromArgb(21,110,83);play.ForeColor=Color.White;Btn(stop,"■ Dừng",delegate{Finish("Đã dừng.");});Btn(save,"Lưu macro",delegate{Save();});Btn(open,"Mở macro",delegate{LoadMacro();});Btn(image,"Thêm ảnh PNG",delegate{AddImage();});Btn(remove,"Xóa bước ảnh",delegate{RemoveImage();});foreach(var b in new[]{record,play,stop,save,open,image,remove})actions.Controls.Add(b);root.Controls.Add(actions,0,3);
  list.Dock=DockStyle.Fill;list.View=View.Details;list.FullRowSelect=true;list.GridLines=false;list.Columns.Add("Thời gian (ms)",145);list.Columns.Add("Thao tác",160);list.Columns.Add("Chi tiết",350);root.Controls.Add(list,0,4);
  details.Dock=DockStyle.Fill;details.ForeColor=Color.FromArgb(80,95,116);root.Controls.Add(details,0,5);
  status.Dock=DockStyle.Fill;status.BackColor=Color.FromArgb(25,42,66);status.ForeColor=Color.White;status.Padding=new Padding(12,8,8,8);status.Text="Mặc định ghi toàn desktop. Dừng khẩn cấp: Ctrl + Shift + F11.";root.Controls.Add(status,0,6);
  timer.Interval=15;timer.Tick+=delegate{TickMode();};mouseProc=MouseHook;keyProc=KeyHook;
  Shown+=delegate{RefreshTargets();};FormClosing+=delegate{Finish("Đóng.");};RefreshUI();
 }
 void Btn(Button b,string caption,EventHandler click){b.Text=caption;b.Size=new Size(124,38);b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderColor=Color.FromArgb(200,210,224);b.BackColor=Color.White;b.Click+=click;}
 void RefreshTargets(){
  targets.Items.Clear();targets.Items.Add(new Target{Desktop=true,Process="Desktop",Title="Toàn desktop"});N.EnumWindows(delegate(IntPtr h,IntPtr l){if(h==Handle||!N.IsWindowVisible(h))return true;var title=new System.Text.StringBuilder(512);N.GetWindowText(h,title,512);if(title.Length==0)return true;uint pid;N.GetWindowThreadProcessId(h,out pid);try{using(var p=Process.GetProcessById((int)pid)){targets.Items.Add(new Target{H=h,Title=title.ToString(),Process=p.ProcessName,Pid=pid});}}catch{}return true;},IntPtr.Zero);
  if(targets.Items.Count>0)targets.SelectedIndex=0;
 }
 void RefreshUI(){
  bool idle=mode==0;record.Enabled=idle;play.Enabled=idle&&macro!=null&&macro.Steps.Count>0;save.Enabled=play.Enabled;open.Enabled=idle;targets.Enabled=idle;refresh.Enabled=idle;keyboard.Enabled=idle;repeats.Enabled=idle;infinite.Enabled=idle;speed.Enabled=idle;demo.Enabled=idle;stop.Enabled=!idle;image.Enabled=idle;remove.Enabled=idle&&macro!=null&&macro.Desktop;
  details.Text=macro==null?"Chưa có kịch bản.":String.Format("{0} thao tác  |  {1:F1} giây  |  {2}  |  {3} × {4}",macro.Steps.Count,macro.Steps.Count==0?0:macro.Steps[macro.Steps.Count-1].Ms/1000.0,macro.Process,macro.Width,macro.Height);
 }
 void RenderList(){list.BeginUpdate();list.Items.Clear();if(macro!=null){int n=Math.Min(macro.Steps.Count,3000);for(int j=0;j<n;j++){var s=macro.Steps[j];var i=new ListViewItem(s.Ms.ToString());i.SubItems.Add(s.Kind);i.SubItems.Add(s.Kind=="kd"||s.Kind=="ku"?((Keys)s.Code).ToString():s.Kind=="image"?"Tìm ảnh PNG duy nhất rồi click":String.Format("({0}, {1})  {2} {3}",s.X,s.Y,s.Code,s.Expected));list.Items.Add(i);}}list.EndUpdate();RefreshUI();}
 static string ScreenLayout(){var a=new List<string>();foreach(var screen in Screen.AllScreens)a.Add(screen.Bounds.ToString());a.Sort();return String.Join(";",a.ToArray());}
 static string ProcessAt(IntPtr h){try{uint pid;N.GetWindowThreadProcessId(h,out pid);using(var p=Process.GetProcessById((int)pid))return p.ProcessName;}catch{return "";}}
 bool DesktopMode{get{return target!=null&&target.Desktop;}}
 bool GetTarget(out N.RECT r){r=new N.RECT();if(DesktopMode){var v=SystemInformation.VirtualScreen;r.L=v.Left;r.T=v.Top;r.R=v.Right;r.B=v.Bottom;return N.GetForegroundWindow()!=IntPtr.Zero;}if(target==null||!N.IsWindow(target.H)||N.GetForegroundWindow()!=target.H||!N.GetWindowRect(target.H,out r))return false;uint pid;N.GetWindowThreadProcessId(target.H,out pid);return pid==target.Pid;}
 bool SameSize(N.RECT r){return macro!=null&&r.R-r.L==macro.Width&&r.B-r.T==macro.Height&&(!macro.Desktop||(r.L==macro.OriginX&&r.T==macro.OriginY&&ScreenLayout()==macro.Layout));}
 void Arm(bool rec){
  target=targets.SelectedItem as Target;if(target==null){MessageBox.Show("Chọn cửa sổ đích trước.");return;}
  if(!rec){try{macro.Validate();}catch(Exception e){MessageBox.Show(e.Message);return;}if(macro.Desktop!=target.Desktop||!String.Equals(macro.Process,target.Process,StringComparison.OrdinalIgnoreCase)){MessageBox.Show("Cửa sổ đích khác ứng dụng đã ghi.");return;}}
  if(rec&&MessageBox.Show((DesktopMode?"Ghi chuột trên toàn desktop, kể cả khi đổi ứng dụng. ":"Chỉ ghi trong cửa sổ đã chọn. ")+(keyboard.Checked?"Ghi cả bàn phím. Không nhập mật khẩu, OTP hoặc dữ liệu nhạy cảm. Không nhận diện được mọi ô mật khẩu. ":"Không ghi bàn phím. ")+"Dừng bằng Ctrl+Shift+F11. Tiếp tục?", "Xác nhận ghi bàn phím",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)!=DialogResult.Yes)return;
  if(!rec&&MessageBox.Show("Macro sẽ điều khiển phạm vi đã chọn, có thể mở ứng dụng và thay đổi dữ liệu. Chỉ phát tệp đáng tin cậy; đóng tài liệu không liên quan. Chuẩn bị trong 4 giây. Dừng: Ctrl+Shift+F11.","Xác nhận phát",MessageBoxButtons.OKCancel,MessageBoxIcon.Information)!=DialogResult.OK)return;
  if(!N.RegisterHotKey(Handle,73,0x4006,0x7A)){MessageBox.Show("Không đăng ký được phím dừng. Đã hủy để an toàn.");return;}
  hotkey=true;mode=rec?1:2;keyEnabled=keyboard.Checked;loopCount=(int)repeats.Value;forever=infinite.Checked;rate=(double)speed.Value;clock.Restart();timer.Start();RefreshUI();status.Text="Chuẩn bị: chuyển sang cửa sổ đích trong 4 giây. Ctrl+Shift+F11 để dừng.";Text="Smart Macro Recorder — CHUẨN BỊ";if(DesktopMode)WindowState=FormWindowState.Minimized;
 }
 void TickMode(){
  try{
   if(mode==1||mode==2){if(clock.ElapsedMilliseconds<4000){status.Text="Chuyển sang cửa sổ đích: "+Math.Ceiling((4000-clock.ElapsedMilliseconds)/1000.0)+" giây";return;}N.RECT r;if(!GetTarget(out r)){Finish("Hủy: cửa sổ đích không ở foreground.");return;}
    if(mode==1){macro=new Macro{Process=target.Process,Desktop=DesktopMode,Width=r.R-r.L,Height=r.B-r.T,OriginX=r.L,OriginY=r.T,Layout=ScreenLayout()};mode=3;lastMove=-1000;lastX=lastY=-1;
     mh=N.SetWindowsHookEx(14,mouseProc,N.GetModuleHandle(null),0);if(mh==IntPtr.Zero)throw new Exception("Không cài được hook chuột.");
     if(keyEnabled){kh=N.SetWindowsHookEx(13,keyProc,N.GetModuleHandle(null),0);if(kh==IntPtr.Zero)throw new Exception("Không cài được hook bàn phím.");}
     Text="Smart Macro Recorder — ĐANG GHI";status.Text="● ĐANG GHI phạm vi đã chọn | Ctrl+Shift+F11 dừng.";
    }else{if(!SameSize(r)){Finish("Hủy: kích thước cửa sổ khác lúc ghi.");return;}mode=4;index=0;cycle=1;blockedSince=-1;pausedMs=0;nextCheck=0;Text="Smart Macro Recorder — ĐANG PHÁT";}
    clock.Restart();return;
   }
   if(mode==0)return;
   N.RECT rect;if(!GetTarget(out rect)||!SameSize(rect)){Finish("Đã dừng: cửa sổ đổi kích thước hoặc mất focus.");return;}
   if(mode==3){if(clock.ElapsedMilliseconds>=3600000||macro.Steps.Count>=99900){Finish("Đã đạt giới hạn ghi.");return;}status.Text=String.Format("● ĐANG GHI | {0} thao tác | Ctrl+Shift+F11",macro.Steps.Count);return;}
   if(mode==4){
    int budget=64;while(index<macro.Steps.Count&&(macro.Steps[index].Ms<=(clock.ElapsedMilliseconds-pausedMs)*rate||blockedSince>=0)&&budget-->0){if(!GetTarget(out rect)||!SameSize(rect)){Finish("Đã dừng: cửa sổ thay đổi.");return;}if(!TryExecute(macro.Steps[index],rect)){if(blockedSince<0)blockedSince=clock.ElapsedMilliseconds;if(clock.ElapsedMilliseconds-blockedSince>10000){Finish("Dừng: không tìm được ảnh hoặc ứng dụng đích sau 10 giây.");return;}status.Text="Đang chờ ứng dụng/ảnh đích...";return;}if(blockedSince>=0){pausedMs+=clock.ElapsedMilliseconds-blockedSince;blockedSince=-1;}index++;}
    status.Text=String.Format("▶ ĐANG PHÁT | vòng {0} | {1}/{2} | Ctrl+Shift+F11",cycle,index,macro.Steps.Count);
    if(index>=macro.Steps.Count&&(clock.ElapsedMilliseconds-pausedMs)*rate>=macro.Steps[macro.Steps.Count-1].Ms+400){if(forever||cycle<loopCount){index=0;cycle++;pausedMs=0;blockedSince=-1;nextCheck=0;clock.Restart();}else Finish("Hoàn tất phát "+cycle+" vòng.");}
   }
  }catch(Exception e){Finish("Dừng vì lỗi: "+e.Message);}
 }
 IntPtr MouseHook(int n,IntPtr w,IntPtr l){
  try{if(n>=0&&mode==3){var m=(N.Mouse)Marshal.PtrToStructure(l,typeof(N.Mouse));N.RECT r;if((m.Flags&1)==0&&GetTarget(out r)&&SameSize(r)&&(DesktopMode||N.GetAncestor(N.WindowFromPoint(m.P),2)==target.H)){
   int x=m.P.X-r.L,y=m.P.Y-r.T,c=0;long now=clock.ElapsedMilliseconds;string k=null;int msg=w.ToInt32();
   if(x>=0&&y>=0&&x<macro.Width&&y<macro.Height){
    if(msg==0x200&&now-lastMove>=25&&(Math.Abs(x-lastX)+Math.Abs(y-lastY)>=3)){k="move";lastMove=now;lastX=x;lastY=y;}
    else if(msg==0x20A){k="wheel";c=(short)(m.Data>>16);}
    else if(msg==0x201||msg==0x204||msg==0x207){c=msg==0x201?1:msg==0x204?2:3;if(heldButtons.Add(c))k="md";}
    else if(msg==0x202||msg==0x205||msg==0x208){c=msg==0x202?1:msg==0x205?2:3;if(heldButtons.Remove(c))k="mu";}
    if(k!=null&&macro.Steps.Count<99900){var step=new Step(now,k,x,y,c);if(DesktopMode&&(k=="md"||k=="wheel"))step.Expected=ProcessAt(N.WindowFromPoint(m.P));macro.Steps.Add(step);}
   }
  }}}catch{}return N.CallNextHookEx(mh,n,w,l);
 }
 IntPtr KeyHook(int n,IntPtr w,IntPtr l){
  try{if(n>=0&&mode==3){var k=(N.Key)Marshal.PtrToStructure(l,typeof(N.Key));N.RECT r;int vk=(int)k.Vk;if((k.Flags&0x10)==0&&vk!=0x7A&&(DesktopMode||(vk!=0x5B&&vk!=0x5C))&&GetTarget(out r)&&SameSize(r)){
   int msg=w.ToInt32();string kind=null;IntPtr fg=DesktopMode?N.GetForegroundWindow():target.H;if(msg==0x100||msg==0x104){if(!N.PasswordField(fg)&&heldKeys.Add(vk))kind="kd";}else if(msg==0x101||msg==0x105){if(heldKeys.Remove(vk))kind="ku";}
   if(kind!=null&&macro.Steps.Count<99900){var step=new Step(clock.ElapsedMilliseconds,kind,0,0,vk);if(DesktopMode&&kind=="kd")step.Expected=ProcessAt(fg);macro.Steps.Add(step);}
  }}}catch{}return N.CallNextHookEx(kh,n,w,l);
 }
 static uint MouseFlag(int c,bool up){return c==1?(up?4u:2u):c==2?(up?16u:8u):(up?64u:32u);}
 bool TryExecute(Step s,N.RECT r){if(s.Kind=="image"){if(clock.ElapsedMilliseconds<nextCheck)return false;nextCheck=clock.ElapsedMilliseconds+500;var p=Vision.OnDesktop(s.Template,new Rectangle(r.L,r.T,r.R-r.L,r.B-r.T));if(!p.HasValue)return false;if(!N.SetCursorPos(p.Value.X,p.Value.Y)||!N.InputMouse(2,0))throw new Exception("Không click được ảnh.");heldButtons.Add(1);if(!N.InputMouse(4,0))throw new Exception("Không nhả được chuột.");heldButtons.Remove(1);return true;}if(DesktopMode&&!String.IsNullOrEmpty(s.Expected)){IntPtr h=s.Kind=="kd"?N.GetForegroundWindow():N.WindowFromPoint(new N.POINT{X=r.L+s.X,Y=r.T+s.Y});if(!String.Equals(ProcessAt(h),s.Expected,StringComparison.OrdinalIgnoreCase))return false;}Execute(s,r);return true;}
 void Execute(Step s,N.RECT r){
  if(s.Kind=="kd"||s.Kind=="ku"){if(s.Kind=="kd"&&N.PasswordField(DesktopMode?N.GetForegroundWindow():target.H))throw new Exception("Không phát bàn phím vào ô mật khẩu hoặc focus không xác định.");bool up=s.Kind=="ku";if(!N.InputKey(s.Code,up))throw new Exception("Windows từ chối nhập phím.");if(up)heldKeys.Remove(s.Code);else heldKeys.Add(s.Code);return;}
  var p=new N.POINT{X=r.L+s.X,Y=r.T+s.Y};if(!DesktopMode&&N.GetAncestor(N.WindowFromPoint(p),2)!=target.H)throw new Exception("Vị trí bị cửa sổ khác che.");if(!N.SetCursorPos(p.X,p.Y))throw new Exception("Không đặt được con trỏ.");
  if(s.Kind=="wheel"){if(!N.InputMouse(0x800,s.Code))throw new Exception("Cuộn thất bại.");}else if(s.Kind=="md"||s.Kind=="mu"){bool up=s.Kind=="mu";if(!N.InputMouse(MouseFlag(s.Code,up),0))throw new Exception("Click thất bại.");if(up)heldButtons.Remove(s.Code);else heldButtons.Add(s.Code);}
 }
 void Finish(string message){
  int before=mode;mode=0;timer.Stop();clock.Reset();if(mh!=IntPtr.Zero){N.UnhookWindowsHookEx(mh);mh=IntPtr.Zero;}if(kh!=IntPtr.Zero){N.UnhookWindowsHookEx(kh);kh=IntPtr.Zero;}if(hotkey){N.UnregisterHotKey(Handle,73);hotkey=false;}
  if(before==4){foreach(int k in heldKeys)N.InputKey(k,true);foreach(int b in heldButtons)N.InputMouse(MouseFlag(b,true),0);}
  if(before==3&&macro!=null){for(int i=macro.Steps.Count-1;i>=0;i--){var s=macro.Steps[i];if((s.Kind=="kd"&&heldKeys.Remove(s.Code))||(s.Kind=="md"&&heldButtons.Remove(s.Code)))macro.Steps.RemoveAt(i);}}
  heldKeys.Clear();heldButtons.Clear();Text="Smart Macro Recorder  |  V2.0";if(before!=0&&WindowState==FormWindowState.Minimized)WindowState=FormWindowState.Normal;status.Text=message;RenderList();
 }
 protected override void WndProc(ref Message m){if(m.Msg==0x312&&m.WParam.ToInt32()==73){Finish("Đã dừng bằng phím khẩn cấp.");return;}base.WndProc(ref m);}
 void AddImage(){try{using(var d=new OpenFileDialog{Filter="PNG icon (*.png)|*.png"}){if(d.ShowDialog()!=DialogResult.OK)return;var info=new FileInfo(d.FileName);if(info.Length>262144)throw new InvalidDataException("Ảnh quá lớn.");byte[] bytes=File.ReadAllBytes(d.FileName);using(var b=Vision.Decode(bytes)){}if(macro==null){var v=SystemInformation.VirtualScreen;macro=new Macro{Desktop=true,Process="Desktop",Width=v.Width,Height=v.Height,OriginX=v.X,OriginY=v.Y,Layout=ScreenLayout()};}if(!macro.Desktop)throw new InvalidDataException("Chỉ thêm ảnh vào macro toàn desktop.");long ms=macro.Steps.Count==0?1000:macro.Steps[macro.Steps.Count-1].Ms+1000;if(ms>3600000||macro.Steps.Count>=99999)throw new InvalidDataException("Macro đã đạt giới hạn.");macro.Steps.Add(new Step(ms,"image",0,0,0){Template=bytes});targets.SelectedIndex=0;RenderList();status.Text="Đã thêm bước tìm ảnh duy nhất và click; mẫu ảnh nằm trong macro.";}}catch(Exception e){MessageBox.Show(e.Message);}}
 void RemoveImage(){if(list.SelectedIndices.Count!=1||macro==null)return;int i=list.SelectedIndices[0];if(macro.Steps[i].Kind!="image"){MessageBox.Show("Chỉ xóa bước ảnh; bước phím/chuột cần giữ cặp nhấn-nhả.");return;}macro.Steps.RemoveAt(i);RenderList();}
 void Save(){try{using(var d=new SaveFileDialog{Filter="Smart Macro (*.macro.xml)|*.macro.xml",FileName="macro.macro.xml"})if(d.ShowDialog()==DialogResult.OK){macro.Save(d.FileName);status.Text="Đã lưu: "+Path.GetFileName(d.FileName);}}catch(Exception e){MessageBox.Show(e.Message);}}
 void LoadMacro(){try{using(var d=new OpenFileDialog{Filter="Smart Macro (*.macro.xml)|*.macro.xml"})if(d.ShowDialog()==DialogResult.OK){macro=Macro.Load(d.FileName);if(macro.Desktop)targets.SelectedIndex=0;RenderList();status.Text="Đã mở: "+Path.GetFileName(d.FileName);}}catch(Exception e){MessageBox.Show(e.Message);}}
}
static class Program {
 [STAThread]static int Main(string[] args){
  if(Array.IndexOf(args,"--self-test")>=0)return Test();
  N.SetProcessDPIAware();Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);Application.Run(new MainForm());return 0;
 }
 public static void Demo(){var f=new Form{Text="Smart Macro — Cửa sổ thử an toàn",Size=new Size(520,370),StartPosition=FormStartPosition.CenterScreen};var text=new TextBox{Multiline=true,Dock=DockStyle.Fill,Font=new Font("Segoe UI",13),Text=""};var b=new Button{Text="Bấm thử (0)",Dock=DockStyle.Top,Height=55};int count=0;b.Click+=delegate{b.Text="Bấm thử ("+(++count)+")";};f.Controls.Add(text);f.Controls.Add(b);f.Show();}
 static int Test(){string path=Path.Combine(Path.GetTempPath(),"smartmacro-"+Guid.NewGuid()+".xml");try{
  var m=new Macro{Width=500,Height=400,Process="test"};m.Steps.Add(new Step(0,"move",1,2,0));m.Steps.Add(new Step(50,"md",10,20,1));m.Steps.Add(new Step(100,"mu",10,20,1));m.Steps.Add(new Step(110,"kd",0,0,65));m.Steps.Add(new Step(120,"ku",0,0,65));m.Save(path);var copy=Macro.Load(path);if(copy.Steps.Count!=5||copy.Steps[2].Ms!=100||copy.Width!=500)return 2;
  copy.Steps.Add(new Step(130,"md",600,0,1));try{copy.Validate();return 3;}catch(InvalidDataException){}
  copy.Steps.RemoveAt(5);copy.Steps.RemoveAt(4);try{copy.Validate();return 4;}catch(InvalidDataException){}
  if(Marshal.SizeOf(typeof(N.INPUT))!=(IntPtr.Size==8?40:28))return 5;
  using(var form=new MainForm()){if(form.Controls.Count==0)return 6;}
  using(var scene=new Bitmap(100,80))using(var needle=new Bitmap(16,16)){using(var g=Graphics.FromImage(needle)){g.Clear(Color.White);g.FillRectangle(Brushes.Navy,4,4,8,8);}using(var g=Graphics.FromImage(scene)){g.Clear(Color.Gray);g.DrawImageUnscaled(needle,20,30);}var hit=Vision.FindUnique(scene,needle);if(!hit.HasValue||hit.Value!=new Point(28,38))return 7;using(var g=Graphics.FromImage(scene))g.DrawImageUnscaled(needle,70,40);if(Vision.FindUnique(scene,needle).HasValue)return 8;using(var ms=new MemoryStream()){needle.Save(ms,ImageFormat.Png);var desk=new Macro{Desktop=true,Process="Desktop",Width=100,Height=80,OriginX=-100,Layout="test"};desk.Steps.Add(new Step(1,"kd",0,0,0x5b));desk.Steps.Add(new Step(2,"ku",0,0,0x5b));desk.Steps.Add(new Step(3,"image",0,0,0){Template=ms.ToArray()});desk.Save(path);var read=Macro.Load(path);if(!read.Desktop||read.OriginX!=-100||read.Steps[2].Template.Length==0)return 10;}}
  return 0;
 }catch{return 9;}finally{try{File.Delete(path);}catch{}}}
}
}
