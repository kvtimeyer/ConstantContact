using SoftPro.Select.Client;
using SoftPro.Select.Client.Profiles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public static class Connect
    {
        // Enviorments
        public static Uri currentUri = new Uri($"{Properties.Settings.Default.SelectUri}");
        public static SelectServer Server { get; set; }

        public static void connect()
        {
            try
            {
                Log.log($"Connecting to {currentUri}");
                Server = new SelectServer(currentUri);
                Server.ChooseProfile += new EventHandler<ChooseProfileEventArgs>(ss_ChooseProfile);
                Environment.SetEnvironmentVariable("SPS_DISABLECERTPIN", "1", EnvironmentVariableTarget.Process);
                Server.EnsureAuthenticated();
                Log.log($"Connected");
            }
            catch (Exception ex)
            {
                Log.log($"Connection Errr: {ex.Message}");
                Environment.Exit(0);
            }
        }

        private static void ss_ChooseProfile(object sender, ChooseProfileEventArgs e)
        {
            // Log into Select under my work profile.
            IProfileInfo Iprofile = e.AvailableProfiles.Where(t => t.Path == $@"Default").FirstOrDefault();
            if (Iprofile != null) { e.SelectedProfile = Iprofile; }
        }
    }
}
