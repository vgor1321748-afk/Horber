using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Collections.Generic;
[assembly:System.Reflection.AssemblyTitle("Horber")]
[assembly:System.Reflection.AssemblyProduct("Horber")]
[assembly:System.Reflection.AssemblyVersion("0.9.5.0")]
[assembly:System.Reflection.AssemblyFileVersion("0.9.5.0")]
class Orbit:Form{ int transparency,previewAlpha;
 static double VisiblePart(int n){return 1-Math.Max(0,Math.Min(70,n))/100.0;}
 double Alpha{get{return VisiblePart(transparency);}}
 const string Profile="https://steamcommunity.com/profiles/76561199560445228/";
 const string Gifts="https://store.steampowered.com/digitalgiftcards/selectgiftcard";
 static void Browse(string url){try{Process.Start(new ProcessStartInfo(url){UseShellExecute=true});}catch(Exception e){MessageBox.Show(e.Message,"Horber");}}
 string[] Sections(){return new[]{L("О программе","About"),L("История обновлений","What's new"),L("Поддержать автора","Support the creator")};}
 void Info(int index){
 var names=Sections();
 using(var d=PanelWindow(names[index],448)){
 d.Icon=Icon;d.ClientSize=new Size(540,448);
 var heading=new Label{Bounds=new Rectangle(24,18,490,43),Font=new Font("Segoe UI",22,FontStyle.Bold,GraphicsUnit.Pixel),Tag="accent",Text=index==0?"Horber   /   0.9.5":names[index]};
 string[] copy={
 L("Быстрые действия для Windows\n\nHorber вырос из идеи управлять повседневными задачами одним движением мыши. Удерживай кнопку вызова, выбери направление и отпусти. Для отмены вернись в центр или нажми Esc.\n\nПрограмма бесплатна. Кнопка «Обучение» запускает пять упражнений без выполнения команд.\n\nДанные и конфиденциальность\nНастройки хранятся на компьютере. Horber Peek может показывать начало текста из буфера. При подтверждении перевода текст отправляется в Google. Чтобы скрыть подсказки колеса, отключи Horber Peek.",
 "Fast helper for Windows\n\nHorber started with a simple idea. Use a single mouse gesture for everyday tasks. Hold your trigger, choose a direction and release. Return to the center or press Esc to cancel.\n\nHorber is free. Choose Tutorial to try five exercises without running commands.\n\nData and privacy\nSettings stay on your computer. Horber Peek can show the beginning of clipboard text. Confirming a translation sends the text to Google. Turn off Horber Peek to hide wheel previews."),
 L("0.9.5   Прозрачность обоих колёс, предпросмотр, сведения о программе и поддержка автора.\n\n0.9   Русский и английский интерфейс, пауза, выключение и перезагрузка с подтверждением.\n\n0.8.1   Подсказки в настройках для новичков.\n\n0.8   Horber Peek, обучение и значки приложений.\n\n0.7   Размер колеса, цвета ячеек, анимации и автозапуск. ORBIT получил имя Horber.\n\n0.1–0.6   Жесты, снимки экрана, перевод, нагрузка, второе колесо и семь тем.",
 "0.9.5   Transparency for both wheels, live preview, app information and creator support.\n\n0.9   Russian and English, pause, shutdown and restart with confirmation.\n\n0.8.1   Settings tips for beginners.\n\n0.8   Horber Peek, interactive tutorial and app icons.\n\n0.7   Wheel size, sector colors, animations and startup settings. ORBIT became Horber.\n\n0.1–0.6   Gestures, screenshots, translation, system monitor, second wheel and seven themes."),
 L("Спасибо, что пользуешься Horber! Все функции бесплатны. Если хочешь поддержать автора, можно подарить цифровую карту Steam.\n\n1. Открой профиль автора и добавь его в друзья.\n2. Когда Steam разрешит отправку, выбери сумму карты и получателя из списка друзей.\n3. Перед оплатой сверь профиль получателя.\n\nSteam ID   76561199560445228\n\nСумма зачисляется в кошелёк Steam. Доступность подарков зависит от региона. Оплата проходит только в Steam.",
 "Thanks for using Horber! All features are free. If you would like to support the creator, you can send a digital Steam gift card.\n\n1. Open the creator's profile and add them as a friend.\n2. Once eligible, choose a gift amount and select the recipient from your Steam friends.\n3. Check the recipient's profile before paying.\n\nSteam ID   76561199560445228\n\nFunds go to the Steam Wallet. Regional restrictions may apply. All payments take place on Steam.")};
 var text=new RichTextBox{Bounds=new Rectangle(25,72,490,296),BorderStyle=BorderStyle.None,ReadOnly=true,DetectUrls=false,Text=copy[index],ScrollBars=RichTextBoxScrollBars.Vertical,Font=new Font("Segoe UI",15,GraphicsUnit.Pixel)};
 var close=new Button{Bounds=new Rectangle(395,387,120,40),Text=L("Закрыть","Close"),FlatStyle=FlatStyle.Flat,DialogResult=DialogResult.Cancel};
 d.CancelButton=close;d.Controls.AddRange(new Control[]{heading,text,close});
 if(index==2){
 var profile=new Button{Text=L("Профиль Steam","Steam profile"),Bounds=new Rectangle(24,387,156,40),FlatStyle=FlatStyle.Flat,Tag="primary"};
 var gift=new Button{Text=L("Подарочные карты","Gift cards"),Bounds=new Rectangle(188,387,196,40),FlatStyle=FlatStyle.Flat};
 profile.Click+=(s,e)=>Browse(Profile);gift.Click+=(s,e)=>Browse(Gifts);d.Controls.AddRange(new Control[]{profile,gift});}
 Decorate(d);text.BackColor=bg;d.ShowDialog(settings);}}
 void Footer(Form f){
 var labels=Sections();for(int i=0;i<3;i++){int j=i;
 var btn=new Button{Text=labels[i],Bounds=new Rectangle(24+287*i,619,278,34),FlatStyle=FlatStyle.Flat};
 btn.Click+=(s,e)=>Info(j);f.Controls.Add(btn);}}

 [DllImport("user32")] static extern bool SetProcessDPIAware();
 [DllImport("user32")] static extern bool RegisterHotKey(IntPtr h,int id,uint mod,int vk);
 [DllImport("user32")] static extern bool UnregisterHotKey(IntPtr h,int id);
 [DllImport("user32")] static extern short GetAsyncKeyState(int k);
 delegate IntPtr Mouse(int n,IntPtr w,IntPtr l);
 [DllImport("user32")] static extern IntPtr SetWindowsHookEx(int type,Mouse cb,IntPtr mod,int tid);
 [DllImport("kernel32")] static extern IntPtr GetModuleHandle(string s);
 [DllImport("user32")] static extern IntPtr CallNextHookEx(IntPtr h,int n,IntPtr w,IntPtr l);
 [DllImport("user32")] static extern bool UnhookWindowsHookEx(IntPtr h);
 [DllImport("kernel32")] static extern bool GetSystemTimes(out long idle,out long kernel,out long user);
 [DllImport("kernel32")] static extern bool GlobalMemoryStatusEx([In,Out] ulong[] b);
 static Color bg,mint,ink,muted,tile,card,edge,subtile;
 static string[] titles;
 static int[] bases={0x10161E,0x151619,0x110E24,0x1B1018,0xE7EFF7,0x000000,0x10151F};
 static int[] accents={0x65F1CA,0xE4E7ED,0xBE99FF,0xFF8198,0x0957B6,0x7BDAFF,0x78BAFF};
 static Color RGB(int n){return Color.FromArgb(255,Color.FromArgb(n));}
 static Color Blend(Color a,Color b,int weight){
 return Color.FromArgb(a.R+(b.R-a.R)*weight/100,a.G+(b.G-a.G)*weight/100,a.B+(b.B-a.B)*weight/100);}
 [DllImport("dwmapi.dll")] static extern int DwmGetColorizationColor(out uint color,out bool opaque);
 int theme,savedTheme;
 void Palette(int n){
 theme=n;bg=RGB(bases[n]);mint=RGB(accents[n]);ink=RGB(n==4?0x152B45:0xF2F5FB);
 muted=Blend(bg,ink,72);card=n==4?Color.White:Blend(bg,ink,5);
 tile=Blend(bg,ink,n==4?10:12);edge=Blend(bg,ink,22);subtile=Blend(bg,mint,16);
 BackColor=bg;Invalidate();}
 static GraphicsPath RoundBox(int x,int y,int w,int h,int radius){
 var p=new GraphicsPath();int r=radius*2;p.AddArc(x,y,r,r,180,90);p.AddArc(x+w-r,y,r,r,270,90);p.AddArc(x+w-r,y+h-r,r,r,0,90);p.AddArc(x,y+h-r,r,r,90,90);p.CloseFigure();return p;}
 static void Card(Graphics g,int x,int y,int w,int h){
 using(var p=RoundBox(x,y,w,h,16))using(var b=new SolidBrush(card))using(var pen=new Pen(Blend(bg,ink,12))){g.FillPath(b,p);g.DrawPath(pen,p);}}
 class ThemeButton:Button{
 public int Index;public bool Selected;bool over;
 protected override void OnMouseEnter(EventArgs e){over=true;base.OnMouseEnter(e);Invalidate();}
 protected override void OnMouseLeave(EventArgs e){over=false;base.OnMouseLeave(e);Invalidate();}
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;g.Clear(bg);
 using(var p=RoundBox(2,2,Width-5,Height-5,11))using(var fill=new SolidBrush(Selected?subtile:card))using(var pen=new Pen(Selected||Focused?mint:over?muted:edge,Selected?2:1)){g.FillPath(fill,p);g.DrawPath(pen,p);}
 using(var b=new SolidBrush(RGB(bases[Index])))using(var pen=new Pen(RGB(accents[Index]),4)){g.FillEllipse(b,12,10,24,24);g.DrawArc(pen,16,14,16,16,-53,302);}
 LabelAt(g,Text,76,22,13,Selected?mint:ink);}}
 void Decorate(Form f){
 f.BackColor=bg;f.ForeColor=ink;
 foreach(Control c in f.Controls){
 string role=c.Tag as string;
 c.ForeColor=role=="accent"?mint:role=="muted"?muted:ink;
 c.BackColor=role=="outer"?bg:card;
 if(c is ComboBox||c is TextBox||c is NumericUpDown)c.BackColor=tile;
 var cb=c as ComboBox;if(cb!=null)cb.FlatStyle=FlatStyle.Flat;
 var btn=c as Button;if(btn!=null){btn.Cursor=Cursors.Hand;btn.FlatAppearance.BorderSize=0;
 bool primary=role=="primary";btn.BackColor=primary?mint:tile;btn.ForeColor=primary?bg:ink;
 btn.FlatAppearance.MouseOverBackColor=primary?Blend(mint,bg,10):subtile;
 btn.FlatAppearance.MouseDownBackColor=primary?Blend(mint,bg,20):edge;}
 var tb=c as ThemeButton;if(tb!=null)tb.Selected=tb.Index==theme;
 }
 f.Invalidate(true);}
 void Header(Form f){
 f.Paint+=(s,e)=>{var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;
 Card(g,24,124,414,430);Card(g,454,124,422,430);
 g.DrawIcon(Icon,new Rectangle(26,15,32,32));
 using(var p=new Pen(edge)){g.DrawLine(p,46,242,416,242);g.DrawLine(p,46,418,416,418);}
 };
 f.Controls.Add(new Label{Text="HORBER",Tag="outer",Font=new Font("Segoe UI",22,FontStyle.Bold,GraphicsUnit.Pixel),Bounds=new Rectangle(68,15,144,36)});
 for(int j=0;j<7;j++){
 int n=j;var chip=new ThemeButton{Index=j,Text=titles[j],AccessibleName=titles[j],FlatStyle=FlatStyle.Flat,Bounds=new Rectangle(22+122*j,60,120,44)};
 chip.Click+=(s,e)=>{Palette(n);Decorate(f);};f.Controls.Add(chip);}
 string[] groups={L("УПРАВЛЕНИЕ","CONTROLS"),L("НАПРАВЛЕНИЯ","DIRECTIONS"),L("СНИМКИ ЭКРАНА","SCREENSHOTS")};
 for(int i=0;i<3;i++)f.Controls.Add(new Label{Text=groups[i],Tag="accent",Bounds=new Rectangle(46,new int[]{140,253,431}[i],250,20),Font=new Font("Segoe UI",12,FontStyle.Bold,GraphicsUnit.Pixel)});
 f.FormClosed+=(s,e)=>Palette(savedTheme);}
 static string[] names;
 string[] icons={"▣","Aa","▥","◎"};
 static string[] triggers;
 int[] map={0,1,2,3},keys={32,81,90},mods={2,6,1};
 int trigger=4,dist=44,first=-1,second=-1;
 static string path=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Orbit-02.txt");
 NotifyIcon tray; Mouse cb; IntPtr hook; Timer timer=new Timer{Interval=15};
 Point start,pivot; Stopwatch watch=new Stopwatch(); bool active;
 Form settings;
 protected override bool ShowWithoutActivation{get{return true;}}
 Label status; bool ready;
 static void Error(Exception ex){
 string log=Path.Combine(Path.GetTempPath(),"Orbit-error.txt");
 try{File.WriteAllText(log,ex.ToString());}catch{log="";}
 MessageBox.Show(ex.Message+"\n"+log,L("Horber 0.9.5 — ошибка","Horber 0.9.5 — error"));}
 static void RefreshNames(){titles=new string[]{L("Мята","Mint"),L("Графит","Graphite"),L("Неон","Neon"),L("Рубин","Ruby"),L("Иней","Frost"),"OLED","Windows"};
types=new string[]{L("Ссылка","Website"),L("Приложение","Application"),L("Папка","Folder"),L("Выключить","Shut down"),L("Перезапуск","Restart")};
names=new string[]{L("Снимок","Capture"),L("Перевод","Translate"),L("Нагрузка","System"),L("Поиск","Search")};
lessons=new string[]{L("Вызов колеса","Open the wheel"),L("Первый жест","First gesture"),L("Поворот","Turn"),L("Предпросмотр","Preview"),L("Второе колесо","Second wheel")};
triggers=new string[]{L("Ctrl + Пробел","Ctrl + Space"),"Ctrl + Shift + Q","Alt + Z",L("Мышь 4 · Назад","Mouse 4 · Back"),L("Мышь 5 · Вперёд","Mouse 5 · Forward"),L("Колесо","Middle button")};}
 static bool english;
 static string L(string ru,string en){return english?en:ru;}
 static void Language(){
 if(File.Exists(path+".lang")){english=File.ReadAllText(path+".lang")=="en";return;}
 using(var f=new Form{Text="Horber 0.9.5",StartPosition=FormStartPosition.CenterScreen,ClientSize=new Size(400,140),BackColor=Color.FromArgb(22,25,34),ForeColor=Color.White,Font=new Font("Segoe UI",15,GraphicsUnit.Pixel)}){
 f.Controls.Add(new Label{Text="Выберите язык   /   Choose your language",Bounds=new Rectangle(22,20,370,36)});
 f.Controls.Add(new Button{FlatStyle=FlatStyle.Flat,Text="Русский",DialogResult=DialogResult.No,Bounds=new Rectangle(22,68,170,44)});
 f.Controls.Add(new Button{FlatStyle=FlatStyle.Flat,Text="English",DialogResult=DialogResult.Yes,Bounds=new Rectangle(208,68,170,44)});
 var result=f.ShowDialog();english=result==DialogResult.Yes;if(result==DialogResult.Yes||result==DialogResult.No)File.WriteAllText(path+".lang",english?"en":"ru");}}
 bool paused,confirming;Button pauseButton;ToolStripItem pauseItem;
 void PauseLabel(){
 string text=paused?L("Возобновить","Resume"):L("Пауза","Pause");pauseItem.Text=text;
 if(pauseButton!=null&&!pauseButton.IsDisposed)pauseButton.Text=text;
 if(status!=null&&!status.IsDisposed)status.Text=paused?L("На паузе","Paused"):ready?L("Вызов: ","Trigger: ")+triggers[trigger]:L("Кнопка занята","Trigger busy");}
 void Pause(){
 if(confirming)return;
 if(!paused){paused=true;Unbind();pending=null;fading=false;Stop();if(training!=null)training.Close();}
 else{paused=false;ready=Bind(trigger);if(!ready){paused=true;MessageBox.Show(L("Выбери другую кнопку.","Choose another trigger."));}}
 PauseLabel();}
 long entered;int held;
 static bool Allowed(int sector,int current,long elapsed){return sector>=0&&sector==current&&elapsed>=3000;}
 void Power(int kind){
 if(paused||confirming||training!=null||(kind!=3&&kind!=4))return;
 confirming=true;
 try{
 string question=kind==3?L("Выключить компьютер сейчас?","Shut down this PC now?"):L("Перезагрузить компьютер сейчас?","Restart this PC now?");
 if(MessageBox.Show(question+"\n\n"+L("Сохрани открытые документы перед продолжением.","Save your open documents before continuing."),"Horber",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
 Process.Start(new ProcessStartInfo(Path.Combine(Environment.SystemDirectory,"shutdown.exe"),kind==3?"/s /t 0":"/r /t 0"){UseShellExecute=false,CreateNoWindow=true});
 }catch(Exception ex){Error(ex);}finally{confirming=false;}}
 [STAThread] static void Main(){
 try{
 try{if(!SetProcessDpiAwarenessContext((IntPtr)(-4)))SetProcessDPIAware();}catch{SetProcessDPIAware();}Application.EnableVisualStyles();
 Application.ThreadException+=(s,e)=>Error(e.Exception);
 bool fresh;
 using(var signal=new System.Threading.EventWaitHandle(false,System.Threading.EventResetMode.AutoReset,"Horber095_Show",out fresh)){
 if(!fresh){signal.Set();return;}
 Language();RefreshNames();using(var o=new Orbit())using(var check=new Timer{Interval=350}){
 check.Tick+=(s,e)=>{if(signal.WaitOne(0))o.Options();};check.Start();
 if(!Environment.GetCommandLineArgs().Contains("--tray")||!o.ready){o.Options();if(o.ready)o.BeginInvoke((Action)o.Welcome);}Application.Run();}
 }}catch(Exception ex){Error(ex);}
 }
 bool disk;
 string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),"ORBIT");
 [DllImport("user32.dll")] static extern void keybd_event(byte key,byte scan,uint flags,UIntPtr info);
 public class Slot {public int Kind{get;set;}public string Title{get;set;}public string Target{get;set;}}
 Slot[] slots=new Slot[8];bool child;int chosen=-1;long hover=-1;Point origin;Bitmap blur;
 static string[] types;
 static string[] glyph={"↗","▣","▤","⏻","↻"};
 static bool Valid(int k,string t){
 if(string.IsNullOrWhiteSpace(t))return false;
 Uri u;if(k==0)return Uri.TryCreate(t,UriKind.Absolute,out u)&&(u.Scheme=="http"||u.Scheme=="https")&&u.Host.Length>0;
 if(k==1)return Path.IsPathRooted(t)&&File.Exists(t)&&string.Equals(Path.GetExtension(t),".exe",StringComparison.OrdinalIgnoreCase);
 return k==2&&Path.IsPathRooted(t)&&Directory.Exists(t);}
 static string[] Encode(Slot[] slots){
 return slots.SelectMany(item=>item==null?new string[]{"-","",""}:new string[]{item.Kind.ToString(),item.Title,item.Target}).ToArray();}
 static Slot[] Decode(string[] lines){
 if(lines.Length!=24)throw new FormatException();
 Slot[] slots=new Slot[8];for(int i=0;i<8;i++){int k;if(int.TryParse(lines[i*3],out k)&&k>=0&&k<=4)slots[i]=new Slot{Kind=k,Title=lines[i*3+1],Target=lines[i*3+2]};}return slots;}
 void Launch(Slot slot){
 if(slot==null||slot.Kind>=3)return;
 try{if(!Valid(slot.Kind,slot.Target))throw new IOException(L("Проверь ссылку или путь в настройках.","Check the URL or path in Settings."));
 var info=new ProcessStartInfo(slot.Target){UseShellExecute=true};
 if(slot.Kind==1)info.WorkingDirectory=Path.GetDirectoryName(slot.Target);
 Process.Start(info);}catch(Exception ex){MessageBox.Show(ex.Message,"Horber");}}
 [DllImport("user32.dll")] static extern bool SetProcessDpiAwarenessContext(IntPtr value);
 int percent=33,enter=1,leave=2;bool animateIn=true,animateOut=true;
 int[] colors=new int[16],working;
 float unit=1;int Px(int v){return (int)Math.Round(unit*v);}
 static float ScaleFor(int w,int h,int p){return Math.Min(w,h)*p/35200f;}
 int threshold{get{return Math.Max(1,Px(dist));}}
 const string RunKey=@"Software\Microsoft\Windows\CurrentVersion\Run";
 static string AutoCmd(){return "\""+Application.ExecutablePath+"\" --tray";}
 static bool Startup(){
 try{using(var key=Microsoft.Win32.Registry.CurrentUser.OpenSubKey(RunKey))return key!=null&&string.Equals(key.GetValue("Horber") as string,AutoCmd(),StringComparison.OrdinalIgnoreCase);}catch{return false;}}
 static void SetStartup(bool on){
 if(on==Startup())return;
 using(var key=Microsoft.Win32.Registry.CurrentUser.CreateSubKey(RunKey)){
 if(on)key.SetValue("Horber",AutoCmd());else key.DeleteValue("Horber",false);}}
 void LoadStyle(){
 try{var v=File.ReadAllLines(path+".horber").Select(int.Parse).ToArray();
 if(v.Length!=21||v[0]<20||v[0]>60||v[1]<0||v[1]>2||v[2]<0||v[2]>2)return;
 percent=v[0];enter=v[1];leave=v[2];animateIn=v[3]==1;animateOut=v[4]==1;colors=v.Skip(5).ToArray();}catch{}}
 static Color Contrast(Color c){
 double l=0;double[] weights={.2126,.7152,.0722};int i=0;
 foreach(byte n in new byte[]{c.R,c.G,c.B}){double a=n/255.0;l+=weights[i++]*(a<=.04045?a/12.92:Math.Pow((a+.055)/1.055,2.4));}
 return l>.179?Color.Black:Color.White;}
 class Sheet:Panel{public Sheet(){DoubleBuffered=true;}}
 Func<bool> Design(Form f){
 working=(int[])colors.Clone();
 var tab=new Button{Bounds=new Rectangle(206,13,220,38),Text=L("Колесо и автозапуск","Wheel and startup"),FlatStyle=FlatStyle.Flat};
 var sheet=new Sheet{Bounds=new Rectangle(34,132,394,414),Visible=false};
 f.Controls.Add(tab);f.Controls.Add(sheet);sheet.BringToFront();
 tab.Click+=(s,e)=>{sheet.Visible=!sheet.Visible;tab.Text=sheet.Visible?L("←  Управление и снимки","← Controls and capture"):L("Колесо и автозапуск","Wheel and startup");};
 Action style=()=>{sheet.BackColor=card;foreach(Control c in sheet.Controls){
 bool field=c is ComboBox||c is NumericUpDown||c is Button;
 c.BackColor=field?tile:card;c.ForeColor=c.Tag!=null?mint:ink;}};
 sheet.VisibleChanged+=(s,e)=>style();f.BackColorChanged+=(s,e)=>style();
 Func<string,int,Label> label=(text,y)=>{var l=new Label{Text=text,Bounds=new Rectangle(12,y,370,23)};sheet.Controls.Add(l);return l;};
 label(L("РАЗМЕР КОЛЕСА","WHEEL SIZE"),9).Tag=1;
 var size=new NumericUpDown{Minimum=20,Maximum=60,Value=percent,Bounds=new Rectangle(272,38,100,29)};
 var info=label(L("Диаметр, % короткой стороны","Diameter, % of shorter side"),41);info.Width=252;
 var pixels=label("",73);Action update=()=>{var r=Screen.FromControl(f).Bounds;pixels.Text=String.Format(L("{0} × {1}   ·   диаметр {2} пикс.","{0} × {1}   ·   diameter {2} px"),r.Width,r.Height,Math.Round(Math.Min(r.Width,r.Height)*size.Value/100));};
 size.ValueChanged+=(s,e)=>update();f.LocationChanged+=(s,e)=>{if(!f.IsDisposed)update();};f.Shown+=(s,e)=>update();update();
 label(L("АНИМАЦИЯ","ANIMATION"),111).Tag=1;
 var checks=new CheckBox[2];var effects=new ComboBox[2];
 for(int i=0;i<2;i++){
 int y=144+42*i;
 var check=checks[i]=new CheckBox{Bounds=new Rectangle(12,y,157,30),Checked=i==0?animateIn:animateOut,Text=i==0?L("Появление","Show"):L("Исчезновение","Hide")};
 var box=effects[i]=new ComboBox{Bounds=new Rectangle(170,y,202,31),DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat,Enabled=check.Checked};
 box.Items.AddRange(new string[]{L("Плавность","Fade"),L("Масштаб","Zoom"),L("Вращение","Spin")});box.SelectedIndex=i==0?enter:leave;
 Tip(check,i==0?L("Сними галочку, чтобы колесо открывалось сразу.","Uncheck to open instantly."):L("Сними галочку, чтобы колесо пропадало сразу после выбора.","Uncheck to hide instantly."));
 Tip(box,L("Плавность меняет прозрачность, масштаб меняет размер, вращение добавляет поворот. Настройки входа и выхода независимы.","Fade changes opacity, zoom changes size and spin adds rotation. Configure each separately."));
 check.CheckedChanged+=(s,e)=>box.Enabled=check.Checked;sheet.Controls.Add(check);sheet.Controls.Add(box);}
 var fadeLabel=label("",241);fadeLabel.Width=200;
 var slider=new TrackBar{Minimum=0,Maximum=70,SmallChange=1,LargeChange=5,TickStyle=TickStyle.None,Value=transparency,Bounds=new Rectangle(210,234,170,41)};
 sheet.Controls.Add(slider);
 Action display=()=>{previewAlpha=slider.Value;fadeLabel.Text=L("Прозрачность  ","Transparency  ")+previewAlpha+"%";f.Invalidate(true);};
 slider.ValueChanged+=(s,e)=>display();display();
 Tip(slider,L("0% — сплошное колесо. Чем выше значение, тем лучше виден фон. Применяется к обоим колёсам.","0% is fully opaque. Higher values reveal more of the desktop. Applies to both wheels."));
 var reset=new Button{FlatStyle=FlatStyle.Flat,Text=L("Вернуть цвета темы обоих колёс","Reset colors on both wheels"),Bounds=new Rectangle(12,289,360,32)};
 reset.Click+=(s,e)=>{Array.Clear(working,0,16);f.Invalidate(true);};
 var auto=new CheckBox{Text=L("Запускать в трее при входе в Windows","Start in the tray when I sign in"),Checked=Startup(),Bounds=new Rectangle(12,340,371,32)};
 label(L("Изменения сохраняются кнопкой «Применить».","Click Apply to save changes."),378);
 Tip(tab,L("Переключает левую панель между настройками жестов и внешнего вида. Изменения не теряются.","Switch panels without losing your edits."));
 Tip(size,L("Диаметр обоих колёс от 20 до 60% короткой стороны монитора. Шаг жеста меняется пропорционально.","Both wheels use 20–60% of the shorter screen side. Gesture distance scales with size."));
 Tip(info,tips.GetToolTip(size));Tip(pixels,L("Примерный диаметр на этом экране. На другом мониторе размер пересчитывается.","Approximate diameter on this monitor. Recalculated on other screens."));
 Tip(reset,L("Сбрасывает цвета всех 16 ячеек. Сами действия остаются на месте.","Reset all 16 colors and keep actions."));
 Tip(auto,L("После входа в Windows Horber запустится в трее. Перед переносом программы отключи и примени настройку.","Starts in the tray. Disable before moving the app."));
 sheet.Controls.AddRange(new Control[]{size,reset,auto});style();
 return ()=>{int[] data=new int[]{(int)size.Value,effects[0].SelectedIndex,effects[1].SelectedIndex,checks[0].Checked?1:0,checks[1].Checked?1:0};
 SetStartup(auto.Checked);File.WriteAllText(path+".alpha",slider.Value.ToString());transparency=slider.Value;File.WriteAllLines(path+".horber",data.Concat(working).Select(v=>v.ToString()).ToArray());
 LoadStyle();return true;};}
 bool fading;Action pending;double fromAlpha;
 void Dismiss(Action after){
 if(fading)return;active=false;
 if(!animateOut||Opacity<.05){Stop();if(after!=null)after();return;}
 fading=true;fromAlpha=Opacity;pending=after;watch.Restart();timer.Interval=15;}
 void Complete(){var a=pending;pending=null;fading=false;Stop();if(a!=null)a();}
 void Motion(Graphics g){
 int effect=fading?leave:enter;float t=(float)(1-Opacity/Alpha);
 if(effect==2)g.RotateTransform((fading?1:-1)*t*28);
 if(effect!=0){float z=1-t*(effect==1?.36f:.12f);g.ScaleTransform(z,z);}}
 void Shape(bool wide){
 int off=wide?84:0;Size=new Size(Px(360+off),Px(360+off));
 using(var p=new GraphicsPath(FillMode.Winding)){p.AddEllipse(4+off,4,352,352);if(wide)p.AddEllipse(4,88,352,352);using(var tr=new Matrix()){tr.Scale(unit,unit);p.Transform(tr);}Region=new Region(p);}}
 void Expand(){
 child=true;held=0;chosen=-1;lastPage=watch.ElapsedMilliseconds;peekPage=0;Opacity=Alpha;
 blur=new Bitmap(60,60);
 using(var g=Graphics.FromImage(blur)){g.Clear(bg);g.TranslateTransform(30,30);g.ScaleTransform(1f/6,1f/6);Ring(g,null,map,-1,true);}
 var r=Screen.FromPoint(start).Bounds;
 Shape(true);Location=new Point(Math.Max(r.Left,Left-Px(84)),Math.Min(r.Bottom-Height,Top));
 origin=new Point(Left+Px(180),Top+Px(264));Cursor.Position=origin;Invalidate();}
 static string Short(string s){return string.IsNullOrEmpty(s)?"—":s.Length>10?s.Substring(0,9)+"…":s;}
 void EditSlot(Form owner,Slot[] draft,int index,int kind){
 using(var d=PanelWindow(types[kind]+"   /   "+(index+1),276)){
 d.Icon=Icon;var old=draft[index];bool same=old!=null&&old.Kind==kind;
 var titleBox=new TextBox{Bounds=new Rectangle(22,51,372,28),MaxLength=16,Text=same?old.Title:""};
 var address=new TextBox{Bounds=new Rectangle(22,132,kind==0?372:285,28),Text=same?old.Target:kind==0?"https://":""};
 var find=new Button{Text=L("Обзор","Browse"),FlatStyle=FlatStyle.Flat,Visible=kind!=0,Bounds=new Rectangle(316,128,78,32)};
 find.Click+=(s,e)=>{if(kind==1){using(var fd=new OpenFileDialog{Filter=L("Приложения (*.exe)|*.exe","Applications (*.exe)|*.exe")})if(fd.ShowDialog(d)==DialogResult.OK){address.Text=fd.FileName;if(titleBox.Text=="")titleBox.Text=Path.GetFileNameWithoutExtension(fd.FileName);}}
 else using(var fd=new FolderBrowserDialog())if(fd.ShowDialog(d)==DialogResult.OK){address.Text=fd.SelectedPath;if(titleBox.Text=="")titleBox.Text=new DirectoryInfo(fd.SelectedPath).Name;}};
 var ok=new Button{Text=L("Готово","Done"),BackColor=mint,ForeColor=bg,FlatStyle=FlatStyle.Flat,Bounds=new Rectangle(22,206,372,42)};
 Tip(titleBox,L("Короткое имя для сектора. Длинные названия сокращаются на колесе.","Short sector label. Long names are shortened."));
 Tip(address,kind==0?L("Вставь адрес с https:// или http://. Сайт откроется в браузере по умолчанию.","Enter an HTTPS or HTTP address to open in your default browser."):kind==1?L("Выбери EXE приложения. Его значок появится на колесе, если Windows сможет его прочитать.","Select an EXE. Its icon appears if Windows can read it."):L("Укажи папку для открытия в Проводнике.","Pick a folder to open in Explorer."));
 Tip(find,L("Выбор файла или папки без ручного ввода пути.","Choose a file or folder."));Tip(ok,L("Вернуться к предпросмотру. Нажми «Применить» в настройках для сохранения.","Return to preview. Click Apply to save."));
 ok.Click+=(s,e)=>{string t=address.Text.Trim().Trim(new char[]{'"'});if(!Valid(kind,t)){MessageBox.Show("Укажи адрес http(s), существующий EXE или папку выбранного типа.");return;}
 draft[index]=new Slot{Kind=kind,Title=titleBox.Text.Trim()==""?types[kind]:titleBox.Text.Trim(),Target=t};d.Close();};
 d.Controls.AddRange(new Control[]{titleBox,address,find,ok,new Label{Text=L("Название на колесе","Wheel label"),Bounds=new Rectangle(22,22,360,24)},new Label{Text=kind==0?L("Адрес сайта","Website URL"):L("Путь","Path"),Bounds=new Rectangle(22,102,360,24)}});
 ok.Tag="primary";Decorate(d);d.AcceptButton=ok;d.ShowDialog(owner);}}
 void Preview(Form f,Slot[] draft,ComboBox[] boxes){
 f.ClientSize=new Size(900,670);f.Icon=Icon;
 var view=new PictureBox{Bounds=new Rectangle(485,178,360,324)};
 var switcher=new Button{Text=L("Основное колесо","Main wheel"),FlatStyle=FlatStyle.Flat,Bounds=new Rectangle(478,140,183,34)};
 var custom=new Button{Text=L("Мои действия","My actions"),FlatStyle=FlatStyle.Flat,Bounds=new Rectangle(669,140,183,34)};
 var help=new Label{TextAlign=ContentAlignment.MiddleCenter,Tag="muted",Font=new Font("Segoe UI",12,GraphicsUnit.Pixel),Bounds=new Rectangle(466,502,398,45)};
 Tip(view,L("ПКМ по сектору меняет цвет. Нажми ↙, чтобы настроить второе колесо.","Right-click for color. Click ↙ for custom actions."));
 Tip(switcher,L("Показывает основные жесты. Четыре прямых направления меняются слева.","Change the four directions on the left."));
 Tip(custom,L("Открой второе колесо. ПКМ по ячейке добавляет сайт, приложение или папку.","Right-click a sector to add an action."));
 bool more=false;int over=-1;
 Action<bool> toggle=val=>{more=val;over=-1;Tip(view,val?L("ПКМ по ячейке → действие или цвет. В работе удерживай ↙ до раскрытия этого колеса.","Right-click for actions or colors. Hold ↙ to open this wheel."):L("ПКМ меняет цвет сектора. Нажми ↙ для настройки второго колеса.","Right-click for color. Click ↙ for custom actions."));custom.Tag=val?"primary":"";switcher.Tag=val?"":"primary";Decorate(f);
 help.Text=val?L("ПКМ — выбор действия или цвета ячейки.\nДля сохранения нажми «Применить».","Right-click to choose an action or color.\nClick Apply to save."):L("ПКМ — цвет ячейки. Нажми ↙ для своих действий.\nОсновные направления меняются слева.","Right-click for color. Click ↙ for custom actions.\nChange directions on the left.");view.Invalidate();};
 switcher.Click+=(s,e)=>toggle(false);custom.Click+=(s,e)=>toggle(true);
 view.Paint+=(s,e)=>{var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;g.TranslateTransform(180,162);g.ScaleTransform(.90f,.90f);Ring(g,more?draft:null,boxes.Skip(1).Select(c=>c.SelectedIndex).ToArray(),over,false);
 if(previewAlpha>0)using(var veil=new SolidBrush(Color.FromArgb((int)(255*previewAlpha/100.0),card)))g.FillEllipse(veil,-176,-176,352,352);};
 Func<Point,int> hit=p=>{int x=(int)((p.X-180)/.9),y=(int)((p.Y-162)/.9);return x*x+y*y>170*170?-1:Dir(x,y,71);};
 view.MouseMove+=(s,e)=>{int i=hit(e.Location);if(i!=over){over=i;view.Invalidate();}};
 view.MouseLeave+=(s,e)=>{over=-1;view.Invalidate();};
 view.MouseClick+=(s,e)=>{int i=hit(e.Location);if(i<0)return;if(e.Button!=MouseButtons.Right){if(!more&&i==5)toggle(true);return;}
 int index=i+(more?8:0);
 var menu=new ContextMenuStrip();
 menu.Items.Add(L("Цвет ячейки…","Sector color…"),null,(a,b)=>{using(var dlg=new ColorDialog{FullOpen=true,Color=working[index]==0?tile:RGB(working[index])})if(dlg.ShowDialog(f)==DialogResult.OK){working[index]=dlg.Color.ToArgb();view.Invalidate();}});
 menu.Items.Add(L("Цвет темы","Theme color"),null,(a,b)=>{working[index]=0;view.Invalidate();});
 if(more){menu.Items.Add(new ToolStripSeparator());for(int j=0;j<5;j++){int k=j;menu.Items.Add(types[j],null,(a,b)=>{if(k>=3)draft[i]=new Slot{Kind=k,Title=types[k],Target=""};else EditSlot(f,draft,i,k);view.Invalidate();});}
 menu.Items.Add(L("Очистить","Clear"),null,(a,b)=>{draft[i]=null;view.Invalidate();});}
 menu.Closed+=(a,b)=>view.Invalidate();menu.Show(view,e.Location);};
 foreach(var c in boxes)c.SelectedIndexChanged+=(s,e)=>view.Invalidate();
 f.Controls.AddRange(new Control[]{view,switcher,custom,help});toggle(false);}
 Orbit(){
 try{transparency=Math.Max(0,Math.Min(70,int.Parse(File.ReadAllText(path+".alpha"))));}catch{transparency=0;}
 FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;TopMost=true;DoubleBuffered=true;Size=new Size(360,360);StartPosition=FormStartPosition.Manual;
 try{uint argb;bool opaque;if(DwmGetColorizationColor(out argb,out opaque)==0){var ac=RGB((int)argb);accents[6]=Blend(ac,Color.White,ac.GetBrightness()<0.5?45:15).ToArgb();}}catch{}
 try{int n=int.Parse(File.ReadAllText(path+".theme"));if(n>=0&&n<titles.Length)savedTheme=n;}catch{}
 peek=!File.Exists(path+".nopeek");LoadStyle();Palette(savedTheme);using(var circle=new GraphicsPath()){circle.AddEllipse(4,4,352,352);Region=new Region(circle);}
 try{var v=File.ReadAllText(path).Split(new char[]{','}, StringSplitOptions.None).Select(int.Parse).ToArray();
 if(v.Length==6&&v[0]>=0&&v[0]<6&&v[1]>=25&&v[1]<=90&&v.Skip(2).OrderBy(i=>i).SequenceEqual(map)){trigger=v[0];dist=v[1];map=v.Skip(2).ToArray();}}catch{}
 try{var cfg=File.ReadAllLines(path+".shots");if(cfg.Length==2&&Path.IsPathRooted(cfg[1])){disk=cfg[0]=="png";folder=cfg[1];}}catch{}
 try{Icon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath)??SystemIcons.Application;}catch{Icon=SystemIcons.Application;}
 try{slots=Decode(File.ReadAllLines(path+".wheel"));}catch{}
 var menu=new ContextMenuStrip();menu.Items.Add(L("Настройки","Settings"),null,(s,e)=>Options());pauseItem=menu.Items.Add(L("Пауза","Pause"),null,(s,e)=>Pause());menu.Items.Add(L("Выход","Exit"),null,(s,e)=>Application.ExitThread());
 tray=new NotifyIcon{Icon=this.Icon,Text="Horber",ContextMenuStrip=menu,Visible=true};tray.DoubleClick+=(s,e)=>Options();
 cb=Hook;timer.Tick+=(s,e)=>Step();ready=Bind(trigger);if(!ready)MessageBox.Show(L("Не удалось назначить вызов. Выбери другую кнопку в настройках.","Trigger unavailable. Choose a different one."));
 }
 protected override void Dispose(bool d){if(d){foreach(var b in art.Values)if(b!=null)b.Dispose();Unbind();timer.Dispose();if(tray!=null)tray.Dispose();}base.Dispose(d);}
 void Unbind(){if(hook!=IntPtr.Zero){UnhookWindowsHookEx(hook);hook=IntPtr.Zero;}if(IsHandleCreated)UnregisterHotKey(Handle,1);}
 bool Bind(int t){
 trigger=t;if(paused)return true;var h=Handle;
 if(t<3)return RegisterHotKey(h,1,(uint)(mods[t]|0x4000),keys[t]);
 hook=SetWindowsHookEx(14,cb,GetModuleHandle(null),0);return hook!=IntPtr.Zero;
 }
 protected override void WndProc(ref Message m){if(m.Msg==786&&m.WParam.ToInt32()==1)Begin();base.WndProc(ref m);}
 IntPtr Hook(int n,IntPtr w,IntPtr l){
 int msg=w.ToInt32();
 if(n>=0 && msg==523 && status!=null && !status.IsDisposed){
 int detected=2+Marshal.ReadInt16(l,10);
 if(detected==3||detected==4)BeginInvoke((Action)(()=>{if(status!=null&&!status.IsDisposed)status.Text=L("Нажата ","Pressed ")+triggers[detected]+(trigger==detected?"   ✓":L("   •   выбери её выше","   •   select above"));}));
 }
 int down=trigger==5?519:523;
 if(n>=0&&(msg==down||msg==down+1)&&(trigger==5||Marshal.ReadInt16(l,10)==trigger-2)){
 bool press=msg==down;BeginInvoke((Action)(()=>{if(press)Begin();else if(active)Finish();}));return (IntPtr)1;}
 return CallNextHookEx(hook,n,w,l);}
 void Begin(){if(paused||confirming)return;if(fading)Complete();if(mode!=0)Stop();if(active)return;practice=training!=null;focus=-1;lines=null;hover=-1;active=true;first=second=-1;start=Cursor.Position;
 var r=Screen.FromPoint(start).Bounds;
 unit=ScaleFor(r.Width,r.Height,percent);Shape(false);int mid=Px(180);Location=new Point(Math.Max(r.Left,Math.Min(r.Right-Width,start.X-mid)),Math.Max(r.Top,Math.Min(r.Bottom-Height,start.Y-mid)));
 if(PointToScreen(new Point(mid,mid))!=start)Cursor.Position=start=new Point(Left+mid,Top+mid);
 watch.Restart();Opacity=animateIn?0:Alpha;Show();timer.Start();}
 public static int Dir(int x,int y,int d){return x*x+y*y<d*d?-1:((int)Math.Round(Math.Atan2(x,-y)*4/Math.PI)+8)%8;}
 int Relative(int a,int b){return b<0||map[a/2]%2==a/2%2?b:(b==0?6:b==6?0:b==2?4:2);}
 string Sub(int a,int b){
 if(a<0||a%2!=0||b<0)return "";
 int i=map[a/2];b=Relative(a,b);
 if(i==0)return b==2?L("Область","Region"):b==6?L("Лассо","Lasso"):"";
 if(i==1)return b==0?L("Английский","English"):b==4?L("Русский","Russian"):"";
 if(i==2)return b==6?L("Диспетчер","Task Mgr"):b==2?L("Топ-5 ЦП","Top 5 CPU"):"";
 return b==0?L("Проводник","Explorer"):b==4?L("Загрузки","Downloads"):"";}
 string NameOf(int i){return i<0?L("Отмена","Cancel"):i==5?L("Мои","Custom"):i==1?L("Пипетка","Picker"):i==3?L("Звук","Sound"):i==7?L("Настройки","Settings"):i%2==0?names[map[i/2]]:L("Отмена","Cancel");}
 void Track(){Track(Cursor.Position);}
 void Track(Point p){
 int x=p.X-start.X,y=p.Y-start.Y;
 if(Dir(x,y,threshold/2)<0){first=second=-1;return;}
 if(first<0){first=Dir(x,y,threshold);pivot=p;return;}
 if(first%2!=0){first=Dir(x,y,threshold);pivot=p;return;}
 if(second<0&&Dir(p.X-pivot.X,p.Y-pivot.Y,Px(12))==first)pivot=p;
 int dx=p.X-pivot.X,dy=p.Y-pivot.Y;
 int side=first%4==0?dx:dy;
 int b=first%4==0?(side>0?2:6):(side>0?4:0);
 if(Math.Abs(side)>=threshold&&Sub(first,b)!="")second=b;
 else if(Math.Abs(side)<threshold*0.65)second=-1;
 }
 [ComImport,Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
 interface Devices{void Skip();void GetDefaultAudioEndpoint(int flow,int role,out Device d);}
 [ComImport,Guid("D666063F-1587-4E43-81F1-B948E807363F"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
 interface Device{void Activate(ref Guid id,int cls,IntPtr p,[MarshalAs(UnmanagedType.IUnknown)]out object obj);}
 [ComImport,Guid("5CDF2C82-841E-4546-9722-0CF74078229A"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
 interface Endpoint{void A();void B();void C();void D();void E();void F();void Scalar(out float v);void H();void I();void J();void K();void L();void Muted(out int m);}
 static string Volume(){
 object obj=null;Devices ds=null;Device d=null;
 try{ds=(Devices)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")));
 ds.GetDefaultAudioEndpoint(0,1,out d);Guid id=typeof(Endpoint).GUID;d.Activate(ref id,23,IntPtr.Zero,out obj);
 float v;int m;((Endpoint)obj).Scalar(out v);((Endpoint)obj).Muted(out m);
 return (m!=0?L("Выкл. ","Muted "):"")+Math.Round(100*v)+" %";
 }catch{return L("Нет данных","No data");}finally{foreach(var o in new object[]{obj,d,ds})if(o!=null)Marshal.ReleaseComObject(o);}}
 Dictionary<string,Bitmap> art=new Dictionary<string,Bitmap>(StringComparer.OrdinalIgnoreCase);
 Bitmap AppIcon(Slot item){
 if(item==null||item.Kind!=1||String.IsNullOrEmpty(item.Target))return null;
 Bitmap b;if(art.TryGetValue(item.Target,out b))return b;
 try{using(var ic=Icon.ExtractAssociatedIcon(item.Target))b=ic.ToBitmap();}catch{b=null;}
 art[item.Target]=b;return b;}
 long lastPage;int peekPage;bool peek=true;int focus=-1;long since,lastPeek,pi,pk,pu;string[] lines;
 void Observe(int n){
 if(!peek&&!practice)return;
 long now=watch.ElapsedMilliseconds;
 if(focus!=n){focus=n;since=now;lastPeek=-2000;lines=null;Invalidate();if(n>=0&&n%2==0&&map[n/2]==2)GetSystemTimes(out pi,out pk,out pu);}
 if(n<0||now-since<700||now-lastPeek<950)return;
 lastPeek=now;string text="";
 if(n==3)text=Volume();
 if(n==7)text=L("Открыть","Open");
 if(n==1)text=L("Цвет HEX","HEX color");
 if(n%2==0)switch(map[n/2]){
 case 0:text=disk?L("Файл PNG","PNG file"):L("В буфер","Clipboard");break;
 case 1:
 if(training!=null)text="Hello world";
 else try{text=Clipboard.ContainsText()?Clipboard.GetText().Trim().Replace('\n',' ').Replace('\r',' '):"";}catch{}
 if(text=="")text=L("Нет текста","No text");break;
 case 2:long a,k,u;ulong[] mem=new ulong[8];mem[0]=64;
 if(GetSystemTimes(out a,out k,out u)&&GlobalMemoryStatusEx(mem)){
 lines=new string[]{L("ЦП ","CPU ")+Math.Round(100*(1-(a-pi)/(double)Math.Max(1,k+u-pk-pu)))+" %",L("ОЗУ ","RAM ")+(mem[0]>>32)+" %"};pi=a;pk=k;pu=u;}break;
 case 3:text=L("Поиск файлов","File search");break;}
 if(text!="")lines=new string[]{text.Length>10?text.Substring(0,10):text,text.Length>10?Short(text.Substring(10)):""};
 Invalidate();}
 void Hint(Graphics g,string heading,string[] rows){
 LabelAt(g,heading,0,-34,11,mint);int i=0;
 foreach(string row in rows.Take(3))LabelAt(g,Short(row),0,-10+19*i++,12,ink);}
 CheckBox beginner;ToolTip tips;
 void Tip(Control c,string text){tips.SetToolTip(c,text);}
 void SetupTips(Form f){
 tips=new ToolTip{InitialDelay=380,ReshowDelay=100,AutoPopDelay=12000,ShowAlways=true};
 var local=tips;f.FormClosed+=(s,e)=>local.Dispose();
 beginner=new CheckBox{Bounds=new Rectangle(718,15,175,36),Text=L("Режим новичка","Beginner mode"),Tag="outer",Checked=File.Exists(path+".beginner")};
 tips.Active=beginner.Checked;
 beginner.CheckedChanged+=(s,e)=>{
 tips.Active=beginner.Checked;
 try{if(beginner.Checked)File.WriteAllText(path+".beginner","1");else File.Delete(path+".beginner");}catch(Exception err){MessageBox.Show(err.Message);}
 if(!beginner.Checked&&training!=null)training.Close();};
 f.Controls.Add(beginner);
 beginner.Click+=(s,e)=>{if(beginner.Checked&&training==null)Teach();};
 Tip(beginner,L("Подсказки появляются при наведении. Сними галочку, чтобы сразу отключить их и завершить тренировку.","Hover for hints. Uncheck to stop training and disable hints."));
 foreach(Control c in f.Controls)if(c is ThemeButton)Tip(c,L("Нажми для предпросмотра темы. Свои цвета ячеек сохранятся. Для сохранения темы нажми «Применить».","Preview a theme. Custom colors stay. Click Apply to save."));
 }
 Form training;int lesson;Label instruction,feedback;Button nextStep;bool practice;
 static string[] lessons;
 void Teach(){
 if(training!=null){training.WindowState=FormWindowState.Normal;training.Activate();return;}if(active||fading)return;
 if(paused){MessageBox.Show(L("Сначала возобнови работу.","Resume Horber first."));return;}if(!ready){MessageBox.Show(L("Сначала выбери доступную кнопку вызова в настройках.","Choose an available trigger first."));return;}
 var t=training=PanelWindow(L("Режим новичка","Beginner mode"),334);t.Icon=Icon;
 var heading=new Label{Bounds=new Rectangle(20,15,384,34),Font=new Font("Segoe UI",18,FontStyle.Bold,GraphicsUnit.Pixel),Tag="accent"};
 instruction=new Label{Bounds=new Rectangle(20,61,380,116)};
 feedback=new Label{Bounds=new Rectangle(20,179,380,68),Tag="accent"};
 nextStep=new Button{Bounds=new Rectangle(206,268,192,42),FlatStyle=FlatStyle.Flat,Tag="primary",Text=L("Дальше","Next")};
 var end=new Button{Bounds=new Rectangle(20,268,170,42),FlatStyle=FlatStyle.Flat,Text=L("Выключить режим","Disable mode")};
 lesson=0;Action refresh=()=>{
 heading.Text=(lesson+1)+" / 5    "+lessons[lesson];
 instruction.Text=L("Удерживай ","Hold ")+triggers[trigger]+". "+new string[]{L("Не двигай мышь и отпусти кнопку в центре. Так отменяется действие.","Release in the center without moving to cancel."),L("Проведи вверх и отпусти. Выбранный сектор увеличится.","Move up and release. The selected sector grows."),L("Сначала веди вверх, затем поверни вправо и отпусти. В центре появится название второго действия.","Move up, then right and release. The secondary action appears in the center."),L("Веди вправо, задержись на секунду до появления подсказки и отпусти.","Move right, wait a second for a hint and release."),L("Веди ↙ и дождись второго колеса. Выбери любую ячейку и отпусти.","Move ↙ and wait for the second wheel. Pick any sector and release.")}[lesson];
 feedback.Text=L("Тренировка безопасна. Команды не выполняются. Можно пробовать сколько угодно раз.","Practice only. No actions run. Repeat as often as you like.");
 nextStep.Enabled=false;nextStep.Text=lesson==4?L("Завершить","Finish"):L("Дальше","Next");};
 nextStep.Click+=(s,e)=>{if(lesson==4)t.Close();else{lesson++;refresh();}};end.Click+=(s,e)=>beginner.Checked=false;
 t.KeyPreview=true;t.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Escape&&!active)t.Close();};t.Controls.AddRange(new Control[]{heading,instruction,feedback,nextStep,end});Decorate(t);refresh();
 t.FormClosed+=(s,e)=>{if(practice&&active)Stop();training=null;if(settings!=null&&!settings.IsDisposed)settings.Activate();};
 t.Show(settings);t.Activate();}
 void Trial(){
 if(!child)Track();
 int n=child?Dir(Cursor.Position.X-origin.X,Cursor.Position.Y-origin.Y,threshold):-1;
 bool ok=lesson==0?first<0:lesson==1?first==0&&second<0:lesson==2?first==0&&second==2:lesson==3?first==2&&lines!=null&&second<0:n>=0;
 string picked=child?(n<0?L("Отмена","Cancel"):L("Ячейка ","Slot ")+(n+1)):second>=0?Sub(first,second):NameOf(first);
 Stop();feedback.Text=picked+(ok?L(" — получилось! Можешь повторить или идти дальше."," — correct! Repeat or continue."):L(" — попробуй ещё раз."," — try again."));nextStep.Enabled=ok;}
 void Welcome(){
 if(File.Exists(path+".skip"))return;
 using(var t=PanelWindow(L("Добро пожаловать","Welcome"),215)){
 t.Icon=Icon;
 var skip=new CheckBox{Bounds=new Rectangle(21,86,370,32),Text=L("Больше не спрашивать","Do not ask again")};
 var yes=new Button{Text=L("Уже умею","I know how"),FlatStyle=FlatStyle.Flat,Bounds=new Rectangle(20,141,148,45)};
 var no=new Button{Text=L("Я новичок · начать","Start tutorial"),Tag="primary",FlatStyle=FlatStyle.Flat,Bounds=new Rectangle(179,141,220,45)};
 t.Controls.AddRange(new Control[]{new Label{Text=L("Уже умеете пользоваться Horber?","Already know how to use Horber?"),Font=new Font("Segoe UI",18,FontStyle.Bold,GraphicsUnit.Pixel),Bounds=new Rectangle(20,24,390,53)},skip,yes,no});
 yes.DialogResult=DialogResult.No;no.DialogResult=DialogResult.Yes;Decorate(t);var answer=t.ShowDialog(settings);if(answer==DialogResult.Yes||answer==DialogResult.No)beginner.Checked=answer==DialogResult.Yes;bool teach=answer==DialogResult.Yes;
 if(skip.Checked)File.WriteAllText(path+".skip","1");if(teach)Teach();}}
 void Step(){
 if(fading){double remaining=1-watch.ElapsedMilliseconds/125.0;if(remaining<=0){Complete();return;}Opacity=fromAlpha*remaining;Invalidate();return;}
 if(GetAsyncKeyState(27)<0){if(practice){Stop();return;}Dismiss(null);return;}
 if(mode!=0){if(mode>=4&&watch.ElapsedMilliseconds-sample>=1000){sample=watch.ElapsedMilliseconds;UpdateStats();}return;}
 if(trigger<3&&GetAsyncKeyState(keys[trigger])>=0){Finish();return;}
 if(child){int i=Dir(Cursor.Position.X-origin.X,Cursor.Position.Y-origin.Y,threshold);if(i!=chosen){chosen=i;entered=watch.ElapsedMilliseconds;held=0;Invalidate();}
 if(i>=0&&slots[i]!=null&&slots[i].Kind>=3&&!practice){int tick=(int)Math.Min(30,(watch.ElapsedMilliseconds-entered)/100);if(tick!=held){held=tick;Invalidate();}}if(i<0&&peek&&watch.ElapsedMilliseconds-lastPage>=1900){lastPage=watch.ElapsedMilliseconds;peekPage++;Invalidate();}return;}
 int f=first,b=second;Track();Observe(second<0?first:-1);
 if(first!=5)hover=-1;else if(hover<0)hover=watch.ElapsedMilliseconds;else if(watch.ElapsedMilliseconds-hover>=250){Expand();return;}
 if(watch.ElapsedMilliseconds<200||Opacity<Alpha-.004||f!=first||b!=second){Opacity=Alpha*(animateIn?Math.Min(1,watch.ElapsedMilliseconds/135.0):1);Invalidate();}}
 void Stop(){serial++;mode=0;body="";pages.Clear();active=false;timer.Stop();timer.Interval=15;Hide();if(child){child=false;Shape(false);blur.Dispose();blur=null;}}
 void Finish(){if(practice){if(training!=null)Trial();else Stop();return;}if(child){int n=Dir(Cursor.Position.X-origin.X,Cursor.Position.Y-origin.Y,threshold);var target=n<0?null:slots[n];if(target!=null&&target.Kind>=3){
 bool ok=Allowed(n,chosen,watch.ElapsedMilliseconds-entered)&&GetAsyncKeyState(27)>=0;
 Stop();if(ok)Power(target.Kind);return;}Dismiss(()=>Launch(target));return;}Track();int a=first,b=second;
 if(a>=0&&a%2==0){int op=map[a/2],sub=Relative(a,b);if(op==1||(op==2&&sub!=6)){Inline(op,sub);return;}}
 Dismiss(()=>Execute(a,b));}
 void Execute(int a,int b){
 if(a==3){keybd_event(0xAD,0,1,UIntPtr.Zero);keybd_event(0xAD,0,3,UIntPtr.Zero);return;}
 if(a==1){var wait=new Timer{Interval=120};wait.Tick+=(s,e)=>{wait.Dispose();try{Pick();}catch(Exception ex){MessageBox.Show(ex.Message,"Horber");}};wait.Start();return;}
 if(a==7){Options();return;}if(a<0||a%2!=0)return;
 int i=map[a/2];var delay=new Timer{Interval=100};delay.Tick+=(s,e)=>{delay.Dispose();try{Run(i,Relative(a,b));}catch(Exception ex){MessageBox.Show(ex.Message,"Horber");}};delay.Start();}
 static void LabelAt(Graphics g,string t,float x,float y,float size,Color c,string font="Segoe UI"){
 using(var f=new Font(font,size,FontStyle.Bold,GraphicsUnit.Pixel))using(var br=new SolidBrush(c))using(var sf=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center})g.DrawString(t,f,br,x,y,sf);}
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(unit,unit);if(child){
 g.InterpolationMode=InterpolationMode.HighQualityBilinear;g.DrawImage(blur,84,0,360,360);
 using(var shade=new SolidBrush(Color.FromArgb(146,5,7,14)))g.FillEllipse(shade,88,4,352,352);
 g.TranslateTransform(180,264);Motion(g);Ring(g,slots,map,chosen,false);return;}
 g.TranslateTransform(180,180);Motion(g);
 using(var brush=new SolidBrush(bg))g.FillEllipse(brush,-176,-176,352,352);
 if(mode!=0){if(pages.Count>0)DrawInline(g);return;}
 Ring(g,null,map,second>=0?second:first,true);}
 void Ring(Graphics g,Slot[] items,int[] layout,int pick,bool live){
 using(var brg=new SolidBrush(bg))g.FillEllipse(brg,-176,-176,352,352);
  for(int i=0;i<8;i++){
 double ang=i*Math.PI/4;float x=(float)Math.Sin(ang)*118,y=-(float)Math.Cos(ang)*118;
 string sub=live?Sub(first,i):"";bool sel=i==pick,enabled=items==null||items[i]!=null;
 using(var p=new GraphicsPath()){
 int outer=sel?175:170,inner=sel?65:71;p.AddArc(-outer,-outer,2*outer,2*outer,i*45-111.5f,43);p.AddArc(-inner,-inner,2*inner,2*inner,i*45-68.5f,-43);p.CloseFigure();
 var set=live||items==slots?colors:working??colors;
 int val=set[i+(items==null?0:8)];
 Color fill=sel?mint:sub!=""?subtile:val!=0?RGB(val):enabled?tile:Blend(bg,ink,6);
 using(var br=new SolidBrush(fill))g.FillPath(br,p);}
 int raw=(live||items==slots?colors:working??colors)[i+(items==null?0:8)];
 Color c=sel?Contrast(mint):sub!=""?mint:raw!=0?Contrast(RGB(raw)):ink;
 string symbol=items!=null?(enabled?glyph[items[i].Kind]:"+"):sub!=""?"↳":i==1?"◉":i==3?"♫":i==5?"✦":i==7?"⚙":icons[layout[i/2]];
 string caption=items!=null?(enabled?(items[i].Kind>=3?types[items[i].Kind]:Short(items[i].Title)):""):sub!=""?sub:i%2==0?names[layout[i/2]]:NameOf(i);
 Bitmap logo=items==null?null:AppIcon(items[i]);int sz=sel?30:25;
 if(logo!=null)g.DrawImage(logo,x-sz/2f,y-10-sz/2f,sz,sz);else LabelAt(g,symbol,x,y-9,sel?26:23,c,"Segoe UI Symbol");LabelAt(g,caption,x,y+14,caption.Length>8?11:12,c);}
 if(live&&lines!=null&&focus==pick&&pick>=0){Hint(g,NameOf(pick),lines);return;}
 if(items==slots&&child&&!practice&&pick>=0&&items[pick]!=null&&items[pick].Kind>=3){
 using(var pen=new Pen(mint,3))if(held>0)g.DrawArc(pen,-60,-60,120,120,-90,held*12);
 Hint(g,types[items[pick].Kind],new string[]{held==30?L("Отпусти","Release"):((30-held)/10.0).ToString("0.0")+L(" с"," s"),L("Esc отмена","Esc cancel")});return;}
 if(items==slots&&child&&(peek||practice)&&pick<0){
 var labels=slots.Where(v=>v!=null).Select(v=>v.Kind>=3?types[v.Kind]:v.Title).ToArray();
 if(labels.Length>0){Hint(g,L("МОИ  ·  ","CUSTOM · ")+labels.Length,labels.Skip(3*(peekPage%((labels.Length+2)/3))).Take(3).ToArray());return;}}
 string middle=items!=null?(pick<0?L("Мои","Custom"):items[pick]==null?L("Свободно","Empty"):(items[pick].Kind>=3?types[items[pick].Kind]:Short(items[pick].Title))):live?(second>=0?Sub(first,second):NameOf(first)):pick<0?L("Колесо","Middle button"):pick%2==0?names[layout[pick/2]]:NameOf(pick);
 LabelAt(g,"HORBER",0,-21,11,mint);LabelAt(g,middle,0,1,14,ink);LabelAt(g,live||items==slots?L("Esc  ·  отмена","Esc · cancel"):items!=null?L("ПКМ · изменить","Right-click · edit"):L("Предпросмотр","Preview"),0,23,10,muted);}
 static Form PanelWindow(string title,int h){
 return new Form{Text="Horber   /   "+title,ClientSize=new Size(420,h),BackColor=bg,ForeColor=ink,Font=new Font("Segoe UI",14,GraphicsUnit.Pixel),StartPosition=FormStartPosition.CenterScreen,FormBorderStyle=FormBorderStyle.FixedSingle,MaximizeBox=false};}
 void Options(){
 if(training!=null){training.Activate();return;}if(settings!=null&&!settings.IsDisposed){settings.WindowState=FormWindowState.Normal;settings.Activate();return;}
 var f=settings=PanelWindow(L("0.9.5   /   Настройки","0.9.5   /   Settings"),670);Header(f);SetupTips(f);Footer(f);
 var teach=new Button{Bounds=new Rectangle(438,13,143,38),Text=L("Обучение","Tutorial"),FlatStyle=FlatStyle.Flat};
 var togglePeek=new CheckBox{Bounds=new Rectangle(594,15,120,36),Checked=peek,Text="Horber Peek",Tag="outer"};
 Tip(teach,L("Пять практических заданий с текущей кнопкой вызова. Во время уроков команды не выполняются.","Five exercises using the current trigger. Actions are disabled in training."));
 Tip(togglePeek,L("Удерживай направление 0,7 с для подсказки в центре. При переводе виден текст буфера. Отключи перед показом экрана.","Hold a direction for 0.7 seconds. Translate previews clipboard text. Turn off before sharing your screen."));
 teach.Click+=(s,e)=>{beginner.Checked=true;Teach();};f.Controls.AddRange(new Control[]{teach,togglePeek});
 string[] labels={L("Вызов","Trigger"),L("↑   Вверх","↑   Up"),L("→   Вправо","→   Right"),L("↓   Вниз","↓   Down"),L("←   Влево","←   Left"),L("Шаг, пикселей","Step, pixels")};
 var boxes=new ComboBox[5];var step=new NumericUpDown{Minimum=25,Maximum=90,Value=dist};
 for(int i=0;i<6;i++){
 int y=i==0?172:i==5?208:284+(i-1)*34;f.Controls.Add(new Label{Text=labels[i],Bounds=new Rectangle(46,y,142,26)});
 Control ctrl=step;if(i<5){var c=boxes[i]=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList};c.Items.AddRange(i==0?triggers:names);c.SelectedIndex=i==0?trigger:map[i-1];ctrl=c;}
 string hint=i==0?L("Удерживай выбранную кнопку для вызова колеса. Во время работы Horber она занята.","Hold to open. Horber reserves this button while active."):i==5?L("Чем меньше шаг, тем короче движение для выбора. Увеличь при случайных срабатываниях.","A shorter step requires less movement. Increase to avoid accidental gestures."):L("Назначь действие на это направление. Все четыре действия должны различаться. При перестановке поменяй обе строки.","Choose a different action for each direction. Change both rows to swap.");
 Tip(ctrl,hint);Tip(f.Controls[f.Controls.Count-1],hint);
 ctrl.Bounds=new Rectangle(198,y-3,218,29);f.Controls.Add(ctrl);}
 var draft=(Slot[])slots.Clone();Preview(f,draft,boxes);var saveDesign=Design(f);
 var output=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Bounds=new Rectangle(198,455,218,29)};
 output.Items.AddRange(new string[]{L("Копировать в буфер","Copy to clipboard"),L("Сохранять PNG","Save PNG")});output.SelectedIndex=disk?1:0;
 var dest=new TextBox{Text=folder,Bounds=new Rectangle(46,499,266,28)};
 var browse=new Button{Text=L("Обзор…","Browse…"),FlatStyle=FlatStyle.Flat,Bounds=new Rectangle(322,496,94,30)};
 browse.Click+=(s,e)=>{using(var dialog=new FolderBrowserDialog{Description=L("Папка для снимков","Screenshot folder"),SelectedPath=dest.Text})if(dialog.ShowDialog(f)==DialogResult.OK)dest.Text=dialog.SelectedPath;};
 dest.Enabled=browse.Enabled=disk;
 output.SelectedIndexChanged+=(s,e)=>{dest.Enabled=browse.Enabled=output.SelectedIndex==1;};
 f.Controls.AddRange(new Control[]{new Label{Text=L("После захвата","After capture"),Bounds=new Rectangle(46,458,142,28)},output,dest,browse});
 status=new Label{Text=ready?L("Активно: ","Active: ")+triggers[trigger]+L("  •  Удерживай для вызова","  •  Hold to open"):L("Вызов недоступен. Выбери другую кнопку.","Choose another trigger."),Tag="outer",Bounds=new Rectangle(26,581,242,26)};
 f.Controls.Add(status);
 var language=new ComboBox{Bounds=new Rectangle(272,578,130,30),DropDownStyle=ComboBoxStyle.DropDownList};
 language.Items.AddRange(new string[]{"Русский","English"});language.SelectedIndex=english?1:0;
 pauseButton=new Button{Bounds=new Rectangle(411,570,140,40),FlatStyle=FlatStyle.Flat};pauseButton.Click+=(s,e)=>Pause();
 f.Controls.AddRange(new Control[]{language,pauseButton});PauseLabel();
 Tip(language,L("Выбери язык и нажми Применить.","Choose a language and click Apply."));
 Tip(pauseButton,L("Сразу освобождает кнопку вызова. Настройки остаются доступны.","Release the trigger and keep settings open."));
 f.MouseDown+=(s,e)=>{if(e.Button==MouseButtons.XButton1||e.Button==MouseButtons.XButton2)status.Text=L("Нажата ","Pressed ")+triggers[e.Button==MouseButtons.XButton1?3:4];};
 var save=new Button{Tag="primary",Text=L("Применить","Apply"),BackColor=mint,ForeColor=bg,FlatStyle=FlatStyle.Flat,Bounds=new Rectangle(694,570,182,40)};
 var quit=new Button{Text=L("Выход","Exit"),FlatStyle=FlatStyle.Flat,Bounds=new Rectangle(560,570,120,40)};
 Tip(output,L("Буфер позволяет сразу вставить снимок через Ctrl+V. PNG сохраняет файл и оставляет буфер без изменений.","Paste with Ctrl+V or save a PNG without changing the clipboard."));
 Tip(dest,L("Полный путь для снимков PNG. Отсутствующая папка создаётся при применении.","Full folder path. Created when you apply."));
 Tip(browse,L("Выбери папку для всех трёх видов снимков.","Choose a folder for all captures."));
 Tip(save,L("Сохранить настройки и свернуть окно. Режим новичка переключается сразу.","Save and minimize. Beginner mode changes immediately."));
 Tip(quit,L("Полностью закрыть Horber и освободить кнопку мыши. Крестик оставляет приложение в трее.","Exit and release the trigger. Closing the window keeps the app in the tray."));
 Tip(status,L("Здесь показана активная кнопка вызова. Нажми боковую кнопку, чтобы проверить её номер.","Current trigger. Press a side button to test."));
 quit.Click+=(s,e)=>Application.ExitThread();
 save.Click+=(s,e)=>{var next=boxes.Skip(1).Select(c=>c.SelectedIndex).ToArray();
 if(next.Distinct().Count()<4){MessageBox.Show(L("Выбери четыре разных действия.","Choose four different actions."));return;}
 string target=folder;bool write=output.SelectedIndex==1;
 if(write)try{target=Environment.ExpandEnvironmentVariables(dest.Text.Trim().Trim(new char[]{'"'}));
 if(!Path.IsPathRooted(target)||Path.GetPathRoot(target).EndsWith(":")||Path.GetPathRoot(target).Length<3)throw new IOException(L("Укажи полный путь к папке.","Enter a full folder path."));
 target=Path.GetFullPath(target);Directory.CreateDirectory(target);
 }catch(Exception err){MessageBox.Show(err.Message,L("Папка снимков","Screenshot folder"));return;}
 int old=trigger;Unbind();if(!Bind(boxes[0].SelectedIndex)){ready=Bind(old);MessageBox.Show(L("Кнопка недоступна. Выбери другую.","Trigger unavailable. Choose another."));return;}
 ready=true;map=next;dist=(int)step.Value;try{saveDesign();if(togglePeek.Checked)File.Delete(path+".nopeek");else File.WriteAllText(path+".nopeek","1");peek=togglePeek.Checked;File.WriteAllLines(path+".shots",new string[]{write?"png":"clip",target});disk=write;folder=target;File.WriteAllText(path,trigger+","+dist+","+string.Join(",",map));File.WriteAllLines(path+".wheel",Encode(draft));slots=(Slot[])draft.Clone();File.WriteAllText(path+".theme",theme.ToString());savedTheme=theme;}catch(Exception ex){MessageBox.Show(ex.Message);return;}status.Text=L("Активно: ","Active: ")+triggers[trigger]+"   ✓";PauseLabel();if((language.SelectedIndex==1)!=english){
 if(training!=null)training.Close();
 File.WriteAllText(path+".lang",language.SelectedIndex==1?"en":"ru");english=!english;RefreshNames();
 tray.ContextMenuStrip.Items[0].Text=L("Настройки","Settings");tray.ContextMenuStrip.Items[2].Text=L("Выход","Exit");
 f.Close();Options();return;}if(!paused)f.WindowState=FormWindowState.Minimized;};
 f.Controls.Add(save);f.Controls.Add(quit);Decorate(f);f.Show();f.Activate();}
 void Run(int i,int b){
 if(i==0){CaptureScreen(b);return;}
 if(i==2){Process.Start("taskmgr.exe");return;}
 if(b>=0){Process.Start("explorer.exe",b==4?"shell:Downloads":"shell:MyComputerFolder");return;}
 var f=PanelWindow(L("Поиск в проводнике","Explorer search"),138);
 var q=new TextBox{Bounds=new Rectangle(22,25,376,32)};var go=new Button{Bounds=new Rectangle(22,71,376,42),Text=L("Найти на этом компьютере   ↵","Search this PC ↵"),FlatStyle=FlatStyle.Flat};
 go.Click+=(s,e)=>{if(q.Text.Trim()=="")return;try{Process.Start("explorer.exe","\"search-ms:query="+Uri.EscapeDataString(q.Text.Trim())+"&crumb=location:%3A%3A%7B20D04FE0-3AEA-1069-A2D8-08002B30309D%7D\"");f.Close();}catch(Exception ex){MessageBox.Show(ex.Message);}};
 f.Controls.Add(q);f.Controls.Add(go);go.Tag="primary";Decorate(f);f.AcceptButton=go;f.Show();f.Activate();}
 static Dictionary<int,Tuple<string,long>> Times(){
 var d=new Dictionary<int,Tuple<string,long>>();foreach(var p in Process.GetProcesses())using(p)try{if(p.Id!=0)d[p.Id]=Tuple.Create(p.ProcessName,p.TotalProcessorTime.Ticks);}catch{}return d;}
 int mode,serial,page;
 string title="",body="",lang="",action="";
 List<string> pages=new List<string>();
 long idle0,k0,u0; Dictionary<int,Tuple<string,long>> previous;
 double cpu=-1,ram;
 long sample;
 void Inline(int i,int b){
 active=false;Opacity=Alpha;mode=i==1?1:b==2?5:4;serial++;action="";cpu=-1;
 title=i==1?(b==0?L("ПЕРЕВОД  /  EN","TRANSLATE / EN"):L("ПЕРЕВОД  /  RU","TRANSLATE / RU")):mode==5?L("ТОП-5   /   ЦП","TOP 5 / CPU"):L("СИСТЕМА","SYSTEM");
 if(i==1){
 lang=b==0?"en":"ru";string t="";
 try{t=Clipboard.GetText().Trim();}catch{}
 if(t.Length==0||t.Length>1500){mode=3;SetBody(L("Скопируй текст длиной от 1 до 1500 символов.","Copy 1–1500 characters."));}
 else{action=L("Отправить в Google","Send to Google");SetBody(t);}
 }else{
 SetBody(L("Измеряю нагрузку…","Measuring…"));previous=mode==5?Times():null;GetSystemTimes(out idle0,out k0,out u0);sample=watch.ElapsedMilliseconds;}
 timer.Interval=70;Invalidate();}
 void SetBody(string t){
 body=t;page=0;pages.Clear();
 using(var g=CreateGraphics())using(var f=new Font("Segoe UI",15,GraphicsUnit.Pixel))
 using(var sf=new StringFormat(StringFormatFlags.LineLimit)){
 while(t.Length>0){int n,lines;g.MeasureString(t,f,new SizeF(252,132),sf,out n,out lines);
 if(n<1)n=1;pages.Add(t.Substring(0,n));t=t.Substring(n);}}
 if(pages.Count==0)pages.Add("");Invalidate();}
 void UpdateStats(){
 long a,k,u;if(!GetSystemTimes(out a,out k,out u))return;
 double total=Math.Max(1,k+u-k0-u0);
 if(mode==5){
 var now=Times();SetBody(string.Join("\n",now.Where(v=>previous.ContainsKey(v.Key)&&previous[v.Key].Item1==v.Value.Item1).Select(v=>new{n=v.Value.Item1,m=Math.Max(0,v.Value.Item2-previous[v.Key].Item2)}).OrderByDescending(v=>v.m).Take(5).Select(v=>string.Format("{0:F1}%   ·   {1}",100*v.m/total,v.n.Substring(0,Math.Min(16,v.n.Length))))));previous=now;}
 else{ulong[] mem=new ulong[8];mem[0]=64;if(GlobalMemoryStatusEx(mem)&&mem[1]>0){
 cpu=Math.Max(0,Math.Min(100,100*(1-(a-idle0)/total)));ram=100.0*(mem[1]-mem[2])/mem[1];Invalidate();}}
 idle0=a;k0=k;u0=u;}
 void DrawInline(Graphics g){
 LabelAt(g,title,0,-118,15,mint);
 if(mode==4&&cpu>=0){
 for(int i=0;i<2;i++){int y=-42+78*i;double value=i==0?cpu:ram;
 LabelAt(g,(i==0?L("Процессор    ","CPU    "):L("Память    ","Memory    "))+value.ToString("F1")+" %",0,y-9,19,ink);
 using(var br=new SolidBrush(edge))g.FillRectangle(br,-106,y+14,212,8);
 using(var br=new SolidBrush(mint))g.FillRectangle(br,-106,y+14,(float)(2.12*value),8);}
 }else{
 using(var f=new Font("Segoe UI",15,GraphicsUnit.Pixel))
 using(var sf=new StringFormat(StringFormatFlags.LineLimit){Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center})
 g.DrawString(pages[page],f,ink.GetBrightness()>0.5?Brushes.White:Brushes.Black,new RectangleF(-126,-82,252,132),sf);
 if(pages.Count>1)LabelAt(g,"◀       "+(page+1)+" / "+pages.Count+"       ▶",0,67,14,mint);}
 if(action!=""){using(var br=new SolidBrush(mint))g.FillRectangle(br,-95,86,190,32);LabelAt(g,action,0,102,14,bg);}
 LabelAt(g,L("Закрыть  ·  Esc","Close · Esc"),0,138,12,muted);}
 protected override void OnMouseDown(MouseEventArgs e){
 base.OnMouseDown(e);if(mode==0||fading)return;
 int x=(int)(e.X/unit)-180,y=(int)(e.Y/unit)-180;
 if(e.Button==MouseButtons.Right||y>122){Dismiss(null);return;}
 if(e.Button!=MouseButtons.Left)return;
 if(y>=50&&y<=84&&pages.Count>1){page=Math.Max(0,Math.Min(pages.Count-1,page+(x<0?-1:1)));Invalidate();return;}
 if(y<86||y>118||Math.Abs(x)>95)return;
 if(mode==1)Translate();else if(mode==3&&action!=""){try{Clipboard.SetText(body);action=L("Скопировано","Copied");}catch{action=L("Повторить копирование","Retry copy");}Invalidate();}}
 async void Translate(){
 int token=serial;string source=body;mode=2;action="";SetBody(L("Перевожу…","Translating…"));
 try{
 System.Net.ServicePointManager.SecurityProtocol=System.Net.SecurityProtocolType.Tls12;
 string url="https://translate.googleapis.com/translate_a/single?client=gtx&sl=auto&tl="+lang+"&dt=t&q="+Uri.EscapeDataString(source);
 string json;
 using(var client=new System.Net.WebClient()){
 client.Encoding=System.Text.Encoding.UTF8;
 var task=client.DownloadStringTaskAsync(new Uri(url));
 if(await System.Threading.Tasks.Task.WhenAny(task,System.Threading.Tasks.Task.Delay(12000))!=task){client.CancelAsync();throw new TimeoutException();}
 json=await task;}
 if(serial!=token)return;
 var root=(object[])new System.Web.Script.Serialization.JavaScriptSerializer().DeserializeObject(json);
 string result=string.Concat(((object[])root[0]).OfType<object[]>().Where(row=>row.Length>0).Select(row=>row[0] as string));
 if(string.IsNullOrWhiteSpace(result))throw new FormatException();
 mode=3;action=L("Скопировать","Copy");SetBody(result);
 }catch{if(serial==token){mode=3;action="";SetBody(L("Перевод недоступен. Проверь интернет или попробуй позже.","Translation unavailable. Check your connection or try later."));}}}
 static string Hex(Color c){return string.Format("#{0:X2}{1:X2}{2:X2}",c.R,c.G,c.B);}
 void Pick(){
 var r=Screen.FromPoint(Cursor.Position).Bounds;
 using(var bmp=new Bitmap(r.Width,r.Height))using(var f=new Canvas()){
 using(var g=Graphics.FromImage(bmp))g.CopyFromScreen(r.Location,Point.Empty,r.Size);
 f.Bounds=r;f.TopMost=true;f.Cursor=Cursors.Cross;f.BackgroundImage=bmp;
 f.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Escape)f.Close();};
 f.MouseMove+=(s,e)=>f.Invalidate();
 f.Paint+=(s,e)=>{var p=f.PointToClient(Cursor.Position);if(!f.ClientRectangle.Contains(p))return;
 var c=bmp.GetPixel(p.X,p.Y);int x=p.X+180<r.Width?p.X+18:p.X-172,y=p.Y+70<r.Height?p.Y+15:p.Y-63;
 using(var br=new SolidBrush(bg))e.Graphics.FillRectangle(br,x,y,154,46);
 using(var br=new SolidBrush(c))e.Graphics.FillRectangle(br,x+8,y+8,30,30);
 e.Graphics.DrawRectangle(Pens.White,x+8,y+8,30,30);LabelAt(e.Graphics,Hex(c),x+95,y+23,17,ink);};
 Point pick=Point.Empty;
 f.MouseDown+=(s,e)=>{pick=e.Location;f.DialogResult=e.Button==MouseButtons.Left?DialogResult.OK:DialogResult.Cancel;};
 if(f.ShowDialog()==DialogResult.OK){string hex=Hex(bmp.GetPixel(pick.X,pick.Y));Clipboard.SetText(hex);tray.ShowBalloonTip(1200,"Horber",hex+L(" в буфере обмена"," copied"),ToolTipIcon.Info);}
 f.BackgroundImage=null;}}
 static string SavePNG(Bitmap bmp,string dir){
 Directory.CreateDirectory(dir);
 string file=Path.Combine(dir,"Orbit_"+DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss_fff")+"_"+Guid.NewGuid().ToString("N").Substring(0,4)+".png");
 using(var stream=new FileStream(file,FileMode.CreateNew,FileAccess.Write))bmp.Save(stream,System.Drawing.Imaging.ImageFormat.Png);
 return file;}
 void CopyImage(Bitmap bmp){if(disk){string file=SavePNG(bmp,folder);tray.ShowBalloonTip(2000,L("Horber · Снимок сохранён","Horber · Screenshot saved"),file,ToolTipIcon.Info);return;}Clipboard.SetImage(bmp);tray.ShowBalloonTip(1300,"Horber",L("Снимок в буфере обмена","Screenshot copied"),ToolTipIcon.Info);}
 static Rectangle Box(Point a,Point b){return Rectangle.FromLTRB(Math.Min(a.X,b.X),Math.Min(a.Y,b.Y),Math.Max(a.X,b.X),Math.Max(a.Y,b.Y));}
 void CaptureScreen(int b){
 var r=Screen.FromPoint(start).Bounds;
 using(var bmp=new Bitmap(r.Width,r.Height)){
 using(var g=Graphics.FromImage(bmp))g.CopyFromScreen(r.Location,Point.Empty,r.Size);
 if(b<0){CopyImage(bmp);return;}
 using(var f=new Canvas()){
 f.Bounds=r;f.BackgroundImage=bmp;f.Cursor=Cursors.Cross;f.TopMost=true;var pts=new List<Point>();Point end=Point.Empty;
 f.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Escape)f.Close();};
 f.MouseDown+=(s,e)=>{if(e.Button!=MouseButtons.Left){f.Close();return;}pts.Add(end=e.Location);};
 f.MouseMove+=(s,e)=>{if(pts.Count>0){end=e.Location;if(b==6)pts.Add(end);f.Invalidate();}};
 f.Paint+=(s,e)=>{var g=e.Graphics;using(var shade=new SolidBrush(Color.FromArgb(95,0,0,0)))g.FillRectangle(shade,f.ClientRectangle);
 if(pts.Count==0){LabelAt(g,b==6?L("Обведи область  ·  Esc для отмены","Draw a selection · Esc to cancel"):L("Выдели область  ·  Esc для отмены","Select a region · Esc to cancel"),r.Width/2,44,20,Color.White);return;}
 using(var pen=new Pen(mint,2)){if(b==6){if(pts.Count>2)g.DrawPolygon(pen,pts.ToArray());}else g.DrawRectangle(pen,Box(pts[0],end));}};
 f.MouseUp+=(s,e)=>{if(pts.Count==0)return;f.Close();
 if(b==6&&pts.Count<3)return;
 var area=b==6?Rectangle.FromLTRB(pts.Min(p=>p.X),pts.Min(p=>p.Y),pts.Max(p=>p.X),pts.Max(p=>p.Y)):Box(pts[0],e.Location);
 area.Intersect(new Rectangle(Point.Empty,bmp.Size));if(area.Width<2||area.Height<2)return;
 using(var clip=new Bitmap(area.Width,area.Height)){
 using(var g=Graphics.FromImage(clip)){g.Clear(Color.White);g.TranslateTransform(-area.X,-area.Y);if(b==6)using(var poly=new GraphicsPath()){poly.AddPolygon(pts.ToArray());g.SetClip(poly);}g.DrawImageUnscaled(bmp,0,0);}
 try{CopyImage(clip);}catch(Exception ex){MessageBox.Show(ex.Message);}}};
 f.ShowDialog();f.BackgroundImage=null;}}}
 class Canvas:Form{public Canvas(){DoubleBuffered=true;StartPosition=FormStartPosition.Manual;FormBorderStyle=FormBorderStyle.None;}}
}
