using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LO1EyeMaxCinemas
{
    public partial class NowPlayingPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            TimerMovieFacts_Tick(sender, e);

        }

        protected void TimerMovieFacts_Tick(object sender, EventArgs e)
        {
            odsRandomMovieFacts.Select();
            lvMovieFacts.DataBind();
        }
        
    }
}