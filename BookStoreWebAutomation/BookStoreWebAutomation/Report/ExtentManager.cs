using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using System.Configuration;
using System.Runtime.CompilerServices;
using static System.Net.WebRequestMethods;
using System.Threading;
using System.IO;

namespace BookStoreWebAutomation.Report
{
    public class ExtentManager
    {
        private static ExtentReports extent;
        private static String filePath = System.Reflection.Assembly.GetExecutingAssembly().Location + "ExtentReports.html";
        private static String mongoHost;
        private static int mongoPort;

        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ExtentReports getExtent()
        {
            if (extent == null)
            {
                try
                {
                    extent = new ExtentReports();
                    extent.AttachReporter(getSparkReporter());
                    //if (ConfigurationManager.AppSettings["REPORTSERVER"].Equals("true"))
                    //{
                    //    extent.AttachReporter(klovReporter());
                    //}

                    //extent.AnalysisStrategy=AnalysisStrategy.Test;
                    //extent.AnalysisStrategy=AnalysisStrategy.Class;
                    extent.AddSystemInfo("Selenium Version", "4.41");
                    extent.AddSystemInfo("Environment", "QA");
                    extent.AddSystemInfo("Execution Type", "Standalone");
                    extent.AddSystemInfo("Test Framework", "Nunit");
                    extent.AddSystemInfo("User", Environment.UserName);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.StackTrace);
                }
            }
            return extent;

        }


        private static ExtentSparkReporter getSparkReporter()
        {
            String path = System.Reflection.Assembly.GetCallingAssembly().CodeBase;
            String actualPath = path.Substring(0, path.LastIndexOf("bin"));
            String projectPath = new Uri(actualPath).LocalPath;
            Directory.CreateDirectory(projectPath.ToString() + "Reports");
            String reportPath = projectPath + "Reports\\ExtentReport.html";
            Console.WriteLine("extent manager: " + reportPath);
            var sparkReporter = new ExtentSparkReporter(reportPath);

            // htmlReporter.LoadConfig(System.Reflection.Assembly.GetExecutingAssembly().Location + "/target/extent.xml");

            setReportName(sparkReporter);
            setReportTheme(sparkReporter);
            return sparkReporter;
        }

        //private static ExtentKlovReporter klovReporter()
        //{
        //    ExtentKlovReporter klov = new ExtentKlovReporter();
        //    if (isMongoPortHostProvided())
        //    {
        //        klov.InitMongoDbConnection(getMongoHost(), getMongoPort());
        //        String klovProjectName = ConfigurationManager.AppSettings["PROJECTNAME"];
        //        String klovReportName = ConfigurationManager.AppSettings["REPORTNAME"];
        //        String projectname = klovProjectName;
        //        String reportname = klovReportName;
        //        if (klovProjectName == null || klovReportName == null)
        //        {
        //            projectname = setProjectName();
        //            reportname = getReportName();
        //        }
        //        klov.ProjectName=projectname;
        //        klov.ReportName=reportname;
        //        klov.InitKlovServerConnection(ConfigurationManager.AppSettings["REPORT_URL"]);
        //    }
        //    return klov;
        //}

        [MethodImpl(MethodImplOptions.Synchronized)]
        public static void setSystemInfoInReport(String parameter, String value)
        {
            if (extent == null)
            {
                getExtent();
            }
            extent.AddSystemInfo(parameter, value);
        }

        private static Boolean isMongoPortHostProvided()
        {
            if (ConfigurationManager.AppSettings["MONGODB_SERVER"] != null
                    && ConfigurationManager.AppSettings["MONGODB_PORT"] != null)
            {
                setMongoHost(ConfigurationManager.AppSettings["MONGODB_SERVER"]);
                setMongoPort(int.Parse(ConfigurationManager.AppSettings["MONGODB_PORT"]));
                return true;
            }
            else
            {
                setMongoHost("localhost");
                setMongoPort(27017);
                return true;
            }

        }

        private static void setMongoPort(object p)
        {
            throw new NotImplementedException();
        }

        private static String getMongoHost()
        {
            return mongoHost;
        }

        private static void setMongoHost(String mongo)
        {
            mongoHost = mongo;
        }

        private static int getMongoPort()
        {
            return mongoPort;
        }

        private static void setMongoPort(int port)
        {
            mongoPort = port;
        }
        private static void setReportTheme(ExtentSparkReporter htmlReporter)
        {
            if (ConfigurationManager.AppSettings["THEME"] != null)
            {
                if (ConfigurationManager.AppSettings["THEME"].Equals("Standard"))
                {
                    htmlReporter.Config.Theme = AventStack.ExtentReports.Reporter.Config.Theme.Standard;
                }
                else
                {
                    htmlReporter.Config.Theme = AventStack.ExtentReports.Reporter.Config.Theme.Dark;
                }
            }
            else
            {
                htmlReporter.Config.Theme = AventStack.ExtentReports.Reporter.Config.Theme.Standard;
            }
        }
        private static void setReportName(ExtentSparkReporter htmlReporter)
        {
            if (ConfigurationManager.AppSettings["REPORTNAME"] != null)
            {
                htmlReporter.Config.DocumentTitle = ConfigurationManager.AppSettings["REPORTNAME"];
                htmlReporter.Config.ReportName = ConfigurationManager.AppSettings["REPORTNAME"];
            }
            else
            {
                htmlReporter.Config.DocumentTitle = "Web Automation";
                htmlReporter.Config.ReportName = "Web Automation";
            }
        }
        private static String getReportName()
        {
            String repName = "Demo QA Test Automation Report";
            if (ConfigurationManager.AppSettings["REPORTNAME"] != null)
            {
                repName = ConfigurationManager.AppSettings["REPORTNAME"];
            }
            return repName;
        }

        private static String setProjectName()
        {
            String projName = "Demo QA Application";
            if (ConfigurationManager.AppSettings["PROJECTNAME"] != null)
            {
                projName = ConfigurationManager.AppSettings["PROJECTNAME"];
            }
            return projName;
        }
    }
}
