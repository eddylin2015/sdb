using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ES_FORMS.MainFormUI;

namespace sdb
{

    public partial class Form1 : Form
    {
        private static MainMenu fmainMenu;
        private static TMainAction iact;
        public Form1(TMainAction iact)
        {
            InitializeComponent();
            this.IsMdiContainer = true;
            Form1.fmainMenu = new MainMenu();
            MenuItem sidebar_mu = fmainMenu.MenuItems.Add(char.ConvertFromUtf32('\u2630'));
            this.Menu = fmainMenu;
            iact.addBaseMenu(this, fmainMenu);
            Form1.iact = iact;
            iact.initCfg();   
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            MessageBox.Show("The form has loaded!");
        }
    }
    public class sdbUser
    {
        public string Name { set; get; }
        public string ProviderName { set; get; }
        public string dbName  { set; get; }
        public string k1 { set; get; }
        public string k2 { set; get; }
    }
    public class TMainForm : ES_FORMS.MainFormUI.MainForm
    {
        static TMainAction iiact;
        public TMainForm(TMainAction iact) : base(iact)
        {
            this.tsb_close.Click += (sender, e) => { this.Close(); };
            iiact = iact;
            CreateDynamicStartButton();
        }
        private void CreateDynamicStartButton()
        {
            // 1. Create the button instance
            Button startButton = new Button();

            // 2. Set button properties
            startButton.Name = "btnStart";
            startButton.Text = "Start";
            startButton.Size = new Size(120, 45);
            startButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            startButton.BackColor = Color.LightGreen;
            startButton.Cursor = Cursors.Hand;

            // 3. Calculate the center position
            // We use ClientSize instead of Size to ignore the window borders and title bar
            int xPosition = (this.ClientSize.Width - startButton.Width) / 2;
            int yPosition = (this.ClientSize.Height - startButton.Height) / 2;

            startButton.Location = new Point(xPosition, yPosition);

            // 4. Anchor the button to 'None' so it floats in the center on resize
            startButton.Anchor = AnchorStyles.None;

            // 5. Wire up the click event handler
            startButton.Click += StartButton_Click;

            // 6. Add the button to the form's Controls collection
            this.Controls.Add(startButton);

            // Bring to front just in case other controls are overlapping it
            startButton.BringToFront();
        }

        // The method that runs when the button is clicked
        private void StartButton_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("The Start button was clicked!", "Success");

            // Optional: You can change the button dynamically after clicking
            iiact.msyslogin_click(sender, e);
            Button btn = (Button)sender;
            btn.Text = "Running...";
            btn.Enabled = false;

        }
    }
    public class TMainAction  : ES_FORMS.MainFormUI.MainFormUIAct
    {
        public List<sdbUser> sdbUsers=new List<sdbUser>();

        public string k1 = "";
        public string k2 = "";
        public Form parentform = null;
        static public string sqlitedb = Assembly.GetExecutingAssembly().Location + ".wdb";
        private SQLiteConnection sql_con = new SQLiteConnection("Data Source=" + sqlitedb);
        public override void initCfg()
        {
            var dbNames = new Dictionary<string, string>(){
              {"MBC_USER_Name", "user.wdb"},
              {"MBC_HOME_Name", "home.wdb"},
              {"MBC_COMP_Name", "comp.wdb"},
              {"MBC_TEMP_Name", "exe.wdb" }
            };

            String temp_s = ConnConfigure.GetConnectionStringByName("MBC_USER_Name");
            ConnectionStringSettingsCollection settings = ConfigurationManager.ConnectionStrings;
            if (settings != null)
            {
                foreach (ConnectionStringSettings cs in settings)
                {
                    Console.WriteLine(cs.Name);
                    string dbname = dbNames.ContainsKey(cs.Name) ? dbNames[cs.Name] : "exe.wdb";
                    string temps__ = cs.ConnectionString;
                    k1 = temps__.Substring(0, temps__.Length - 12);
                    k2 = temps__.Substring(temps__.Length - 12, 12);
                    sdbUsers.Add(new sdbUser() { Name = cs.Name, ProviderName = cs.ProviderName ,dbName = dbname, k1 = k1, k2 = k2 });
                }
            }
            string msg = ConnConfigure.ToggleConfigEncryption("sdb.exe");
            if (temp_s != null)
            {
                string[] aaattt = temp_s.Split(':');
                temp_s = aaattt[aaattt.Length - 1];
                k1 = temp_s.Substring(0, temp_s.Length - 12);
                k2 = temp_s.Substring(temp_s.Length - 12, 12);
            }
            else
            {
                throw new Exception("Conn STR ERR");
            }

        }

        public override void addBaseMenu(Form mainForm, MainMenu fmainMenu)
        {
            base.addBaseMenu(mainForm, fmainMenu);
            parentform = mainForm;
            if(parentform.Menu == null) parentform.Menu = new MainMenu();
            MenuItem mi_file = parentform.Menu.MenuItems.Add("A.SYSTEM");
            MenuItem GENKEY_mu = mi_file.MenuItems.Add("GENKEY", (sender, e) =>
            {
                FormTXT ft = new FormTXT();
                ft.MdiParent = parentform;
                ft.Text = ((MenuItem)sender).Text;
                string[] tdsAlg = Pub.GenKeys();

                //using (TripleDESCryptoServiceProvider tdsAlg = new TripleDESCryptoServiceProvider())
                //{
                ft.ApendTxt(tdsAlg[0]);
               ft.ApendTxt("\n");
                ft.ApendTxt(tdsAlg[1]);
               //}
                ft.Show();
            });
        }
        public void AddMenuItems()
        {
            MenuItem menu_data = parentform.Menu.MenuItems.Add("DATA");
            MenuItem f_lis = menu_data.MenuItems.Add("list");
            f_lis.Click += (sender0, e0) =>
            {
                FormTXT ft = new FormTXT();
                ft.MdiParent = parentform;
                ft.Text = ((MenuItem)sender0).Text;
                sql_con.Open();
                SQLiteCommand cmd = new SQLiteCommand("select txt from  sdb", sql_con);
                FormLogin lgn0 = new FormLogin();
                if (lgn0.ShowDialog() == DialogResult.OK)
                {
                    if (lgn0.enryptpwd.Trim().Equals(k1.Substring(0, 3).ToLower()))
                    {
                        using (SQLiteDataReader rd = new SQLiteCommand("select rowid,txt from  sdb", sql_con).ExecuteReader())
                            while (rd.Read())
                            {
                                ft.ApendTxt(String.Format("{0} {1}\n", rd.GetInt16(0), Pub.deenc(rd.GetString(1), k1, k2)));
                            }
                    }
                    else
                    {
                        using (SQLiteDataReader rd = new SQLiteCommand("select rowid,txt from  sdb", sql_con).ExecuteReader())
                            while (rd.Read())
                            {
                                string dec = Pub.deenc(rd.GetString(1), k1, k2);
                                ft.ApendTxt(String.Format("{0} {1,10}\n", rd.GetInt16(0), dec.Substring(0, dec.Length > 10 ? 10 : dec.Length / 2)));
                            }
                    }
                }
                sql_con.Close();
                ft.Show();
            };
            MenuItem f_add = menu_data.MenuItems.Add("add");
            f_add.Click += (sender0, e0) =>
            {
                FormInputTXT ft = new FormInputTXT();
                ft.Text = ((MenuItem)sender0).Text;
                if (ft.ShowDialog() == DialogResult.OK)
                {
                    sql_con.Open();
                    SQLiteCommand cmd = new SQLiteCommand("insert into sdb(txt)values(?)", sql_con);
                    cmd.Parameters.Add("@txt", DbType.String);
                    cmd.Parameters["@txt"].Value = Pub.enc(ft.GetRes, k1, k2);
                    cmd.ExecuteNonQuery();
                    sql_con.Close();
                }
            };
            MenuItem f_qry = menu_data.MenuItems.Add("qry");
            f_qry.Click += (sender0, e0) =>
            {
                FormInputTXT ft = new FormInputTXT();
                ft.Text = ((MenuItem)sender0).Text;
                if (ft.ShowDialog() == DialogResult.OK)
                {
                    sql_con.Open();
                    SQLiteCommand cmd = new SQLiteCommand("select rowid,txt from sdb  where rowid=?", sql_con);
                    cmd.Parameters.Add("@rowid", DbType.Int16);
                    int rowid = -1;
                    if (int.TryParse(ft.GetRes, out rowid))
                    {
                        cmd.Parameters["@rowid"].Value = rowid;
                        FormLogin lgn0 = new FormLogin();
                        if (lgn0.ShowDialog() == DialogResult.OK)
                        {
                            if (lgn0.enryptpwd.Trim().Equals(k1.Substring(0, 3).ToLower()))
                            {
                                using (SQLiteDataReader rd = cmd.ExecuteReader())
                                {
                                    FormTXT rtft = new FormTXT();
                                    rtft.MdiParent = parentform;
                                    rtft.Text = ((MenuItem)sender0).Text;
                                    while (rd.Read())
                                    {
                                        rtft.ApendTxt(String.Format("{0} {1}\n", rd.GetInt16(0), Pub.deenc(rd.GetString(1), k1, k2)));
                                    }
                                    rtft.Show();
                                }
                            }
                        }
                    }
                    sql_con.Close();
                }
            };
            menu_data.MenuItems.Add("-");

            MenuItem f_del = menu_data.MenuItems.Add("del");
            f_del.Click += (sender0, e0) =>
            {
                FormInputTXT ft = new FormInputTXT();
                ft.Text = ((MenuItem)sender0).Text;
                if (ft.ShowDialog() == DialogResult.OK)
                {
                    sql_con.Open();
                    SQLiteCommand cmd = new SQLiteCommand("delete from sdb  where rowid=?", sql_con);
                    cmd.Parameters.Add("@rowid", DbType.Int16);
                    int rowid = -1;
                    if (int.TryParse(ft.GetRes, out rowid))
                    {
                        cmd.Parameters["@rowid"].Value = rowid;
                        cmd.ExecuteNonQuery();
                    }
                    sql_con.Close();
                }
            };
            MenuItem maintian_tools_mu = parentform.Menu.MenuItems.Add("DB");
            parentform.Menu.MenuItems.Add("Sync d:/code/backup", (_sender,_e) => {
                string sourceFile = sqlitedb;
                string destinationFolder = "d:/code/bakup/";
                try
                {
                    if (string.IsNullOrWhiteSpace(sourceFile) || !File.Exists(sourceFile))
                    {
                        //Console.WriteLine("Error: Source file does not exist.");
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(destinationFolder))
                    {
                        //Console.WriteLine("Error: Destination folder path is invalid.");
                        return;
                    }
                    if (!Directory.Exists(destinationFolder))
                    {
                        Directory.CreateDirectory(destinationFolder);
                    }
                    // Get file name from source path
                    string fileName = Path.GetFileName(sourceFile);
                    // Combine folder path and file name
                    string destinationFile = Path.Combine(destinationFolder, fileName);
                    // Copy file (overwrite if exists)
                    File.Copy(sourceFile, destinationFile, overwrite: true);
                    //Console.WriteLine($"File copied successfully to: {destinationFile}");
                }
                catch (UnauthorizedAccessException)
                {
                    //Console.WriteLine("Error: Access denied. Check file/folder permissions.");
                }
                catch (IOException ex)
                {
                    //Console.WriteLine($"I/O Error: {ex.Message}");
                }
                catch (Exception ex)
                {
                    //Console.WriteLine($"Unexpected error: {ex.Message}");
                }
    });
            MenuItem DBGRID_mu = maintian_tools_mu.MenuItems.Add("DB GRID");
            MenuItem SQL__mu = maintian_tools_mu.MenuItems.Add("SQL CMD");
            maintian_tools_mu.MenuItems.Add("view compare db", (_sender, _e) =>
            {
                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.InitialDirectory = "c:\\"; // Set starting folder
                    openFileDialog.Filter = "sqlite files (*.sqlite)|*.sqlite|wdb files (*.wdb)|*.wdb|All files (*.*)|*.*";
                    openFileDialog.FilterIndex = 1;

                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        // Full path of the selected file
                        string filePath = openFileDialog.FileName;
                        if (File.Exists(filePath))
                        {
                            FormLogin lgn0 = new FormLogin();
                            if (lgn0.ShowDialog() == DialogResult.OK)
                            {
                                if (lgn0.enryptpwd.Trim().Equals(k1.Substring(0, 3).ToLower()))
                                {
                                    FormTXT ft = new FormTXT();
                                    ft.MdiParent = parentform;
                                    ft.Text = ((MenuItem)_sender).Text;
                                    SQLiteConnection sql_con_compare = new SQLiteConnection("Data Source=" + filePath);
                                    {
                                        sql_con_compare.Open();
                                        using (SQLiteDataReader rd = new SQLiteCommand("select rowid,txt from  sdb", sql_con_compare).ExecuteReader())
                                            while (rd.Read())
                                            {
                                                ft.ApendTxt(String.Format("{0} {1}\n", rd.GetInt16(0), Pub.deenc(rd.GetString(1), k1, k2)));
                                            }
                                        sql_con_compare.Close();
                                    }
                                    ft.Show();
                                }
                            }
                        }
                    }
                }

                MessageBox.Show("TODO");
            });
            maintian_tools_mu.MenuItems.Add("merge db", (_sender, _e) => {
                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.InitialDirectory = "c:\\"; // Set starting folder
                    openFileDialog.Filter = "sqlite files (*.sqlite)|*.sqlite|wdb files (*.wdb)|*.wdb|All files (*.*)|*.*";
                    openFileDialog.FilterIndex = 1;

                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        // Full path of the selected file
                        string filePath = openFileDialog.FileName;
                        if (File.Exists(filePath))
                        {
                            // Use filePath as needed
                            //Console.WriteLine(filePath);
                            List<string> cmpr_list = new List<string> {  };
                            List<string> ori_list = new List<string> {  };
                            SQLiteConnection sql_con_compare = new SQLiteConnection("Data Source=" + filePath);
                            {
                                sql_con_compare.Open();
                                using (SQLiteDataReader rd = new SQLiteCommand("select rowid,txt from  sdb", sql_con_compare).ExecuteReader())
                                    while (rd.Read())
                                    {
                                        cmpr_list.Add(String.Format("{0}", Pub.deenc(rd.GetString(1), k1, k2)));
                                    }
                                sql_con_compare.Close();
                            }
                            sql_con.Open();
                            {
                                using (SQLiteDataReader rd = new SQLiteCommand("select rowid,txt from  sdb", sql_con).ExecuteReader())
                                    while (rd.Read())
                                    {
                                        ori_list.Add(String.Format("{0}", Pub.deenc(rd.GetString(1), k1, k2)));
                                    }
                            }
                            sql_con.Close();


                            FormLogin lgn0 = new FormLogin();
                            if (lgn0.ShowDialog() == DialogResult.OK)
                            {
                                if (lgn0.enryptpwd.Trim().Equals(k1.Substring(0, 3).ToLower()))
                                {
                                    FormTXT ft = new FormTXT();
                                    ft.MdiParent = parentform;
                                    ft.Text = ((MenuItem)_sender).Text;
                                    foreach(string s in cmpr_list)
                                    {
                                        if (!ori_list.Contains(s))
                                        {
                                            ft.ApendTxt(String.Format("Add_Item: {0}\n", s));
                                        }
                                    }
                                    foreach(string s in ori_list)
                                    {
                                        if (!cmpr_list.Contains(s))
                                        {
                                            ft.ApendTxt(String.Format("Ori_Diff: {0}\n", s));
                                        }
                                    }
                                    ft.Show();
                                }
                            }
                        }
                    }
                }
                
                MessageBox.Show("TODO");    

            });

            MenuItem updatekey_mu = maintian_tools_mu.MenuItems.Add("Update key");
            updatekey_mu.Click += (sender0, e0) =>
            {

                FormTXT ft = new FormTXT();
                ft.MdiParent = parentform;
                ft.Text = ((MenuItem)sender0).Text;
                string nkey = null;
                string nIV = null;
                string[] tdsAlg = Pub.GenKeys();
                nkey=tdsAlg[0];
                nIV = tdsAlg[1];
                ft.ApendTxt(nkey);
                ft.ApendTxt("\n");
                ft.ApendTxt(nIV);
                ft.ApendTxt("\n");
                ft.Show();
                sql_con.Open();
                FormLogin lgn0 = new FormLogin();
                if (lgn0.ShowDialog() == DialogResult.OK)
                {
                    //if (lgn0.enryptpwd.Trim().Equals(temp_s.Substring(0, 3).ToLower()))
                    if (lgn0.enryptpwd.Trim().Equals(k1.Substring(0, 3).ToLower()))
                    {
                        using (SQLiteDataReader rd = new SQLiteCommand("select rowid,txt,title from  sdb", sql_con).ExecuteReader())
                            while (rd.Read())
                            {
                                // String dec = Pub.enc(rd.GetString(2), k1, k2);
                                // String upd_temp_text=String.Format("update sdb set temptet='{1}' where rowid= {0}\n", rd.GetInt16(0), dec);
                                // SQLiteCommand cmd0=new SQLiteCommand(upd_temp_text, sql_con);
                                // ft.ApendTxt( cmd0.ExecuteNonQuery().ToString());
                                // ft.ApendTxt("\n");
                                String dec = Pub.deenc(rd.GetString(1), k1, k2);
                                String upd_temp_text = String.Format("update sdb set temptext='{1}' where rowid= {0}\n", rd.GetInt16(0), Pub.enc(dec, nkey, nIV));
                                SQLiteCommand cmd0 = new SQLiteCommand(upd_temp_text, sql_con);
                                ft.ApendTxt(cmd0.ExecuteNonQuery().ToString());
                            }
                    }
                }
                sql_con.Close();
                ft.Show();
            };
        }
        public override void msyslogin_click(object sender, EventArgs e)
        {
            base.msyslogin_click(sender, e);
            FormLogin lgn = new FormLogin();
            if (lgn.ShowDialog() == DialogResult.OK)
            {
                if (lgn.enryptpwd.Trim().Equals(k1.Substring(0, 6).ToLower()))
                {
                    ES_FORMS.Dialogs.ToastForm.ShowToast("success", "login suc");
                    FileInfo f = new FileInfo(sqlitedb);
                    if (!f.Exists)
                    {
                        SQLiteConnection.CreateFile(sqlitedb);
                        sql_con.Open();
                        SQLiteCommand cmd = new SQLiteCommand("Create Table sdb(id INTEGER PRIMARY KEY ASC, txt TEXT,title TEXT,subtitle TEXT,item TEXT, temptext TEXT)", sql_con);
                        MessageBox.Show(cmd.ExecuteNonQuery().ToString());
                        sql_con.Close();
                        AddMenuItems();
                    } else { 
                        AddMenuItems();
                    }
                }
                else
                {
                    foreach (sdbUser u in sdbUsers)
                    {
                        if (lgn.enryptpwd.Trim().Equals(u.k1.Substring(0, 6).ToLower()))
                        {
                            Console.WriteLine("Login suc");
                            sqlitedb = sqlitedb.Replace("exe.wdb", u.dbName);
                            Console.WriteLine(sqlitedb);
                            FileInfo f = new FileInfo(sqlitedb);
                            if (!f.Exists)
                            {
                                SQLiteConnection.CreateFile(sqlitedb);
                                sql_con = new SQLiteConnection("Data Source=" + sqlitedb);
                                k1 = u.k1;
                                k2 = u.k2;
                                sql_con.Open();
                                SQLiteCommand cmd = new SQLiteCommand("Create Table sdb(id INTEGER PRIMARY KEY ASC, txt TEXT,title TEXT,subtitle TEXT,item TEXT, temptext TEXT)", sql_con);
                                MessageBox.Show(cmd.ExecuteNonQuery().ToString());
                                sql_con.Close();
                            }
                            else
                            {
                                sql_con = new SQLiteConnection("Data Source=" + sqlitedb);
                                k1 = u.k1;
                                k2 = u.k2;
                            }
                            AddMenuItems();
                        }
                    }
                }
            }
        }
        public class ConnConfigure
        {
            static void GetConnectionStrings()
            {
                ConnectionStringSettingsCollection settings =  ConfigurationManager.ConnectionStrings;
                //if (settings != null)
                //{
                //    foreach (ConnectionStringSettings cs in settings)
                //    {
                //        String temps = String.Format("con_str:Name:{0};Provider:{1};ConStr:{2}", cs.Name, cs.ProviderName, cs.ConnectionString);
                //        MessageBox.Show(temps);
                //    }
                //}
            }
            public static string GetConnectionStringByName(string name)
            {
                string returnValue = null;
                ConnectionStringSettings cs =
                    ConfigurationManager.ConnectionStrings[name];
                if (cs != null)
                {
                    returnValue = String.Format("con_str:Name:{0};Provider:{1};ConStr:{2}", cs.Name, cs.ProviderName, cs.ConnectionString);
                }
                return returnValue;
            }

            public static string ToggleConfigEncryption(string exeConfigName)
            {
                try
                {
                    Configuration config = ConfigurationManager.OpenExeConfiguration(exeConfigName);
                    ConnectionStringsSection section = config.GetSection("connectionStrings")
                    as ConnectionStringsSection;
                    if (section.SectionInformation.IsProtected)
                    {
                        //section.SectionInformation.UnprotectSection();
                    }
                    else
                    {
                        section.SectionInformation.ProtectSection("DataProtectionConfigurationProvider");
                    }
                    config.Save();
                    String msg = String.Format("Protected={0}", section.SectionInformation.IsProtected);
                    return msg;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                return null;
            }

        }
    }
    //public class TMainAction
    //{
    //    public Form mainForm = null;
    //    public string k1 = "";
    //    public string k2 = "";
    //    public Form parentform = null;
    //    static public string sqlitedb = Assembly.GetExecutingAssembly().Location + ".wdb";
    //    private SQLiteConnection sql_con = new SQLiteConnection("Data Source=" + sqlitedb);
    //    public MainFormUIAct(){ }
    //    public virtual void addBaseMenu(Form mainForm, MainMenu fmainMenu)
    //    {
    //        if (this.mainForm == null) this.mainForm = mainForm;
    //        MenuItem msys = fmainMenu.MenuItems.Add("系統&SYS");
    //    }
    //    public virtual void initCfg() { }
    //    public virtual void logMsg(string msg) { }
    //    public virtual void msyslogin_click(Object sender, EventArgs e) { mainForm.Close(); }
    //    public virtual void msyslogout_click(Object sender, EventArgs e) { mainForm.Close(); }
    //    private void msysChgPWD_click(Object sender, EventArgs e) { mainForm.Close(); }
    //}
}
