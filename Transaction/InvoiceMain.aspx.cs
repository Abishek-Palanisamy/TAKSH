using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using Altius.BusinessAccessLayer.BALDataAccess;




public partial class Transaction_InvoiceMain : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    TransactionNoGenerate CommonClass_Function = new TransactionNoGenerate();
    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionFinYearCode;
    string SessionFinYearVal;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("../Default.aspx");
            Response.Write("Your session expired");
        }
        SessionCcode = Session["Ccode"].ToString();
        SessionLcode = Session["Lcode"].ToString();
        SessionUserName = Session["Usernmdisplay"].ToString();
        SessionUserID = Session["UserId"].ToString();
        SessionFinYearCode = Session["FinYearCode"].ToString();
        SessionFinYearVal = Session["FinYear"].ToString();
        if (!IsPostBack)
        {
            Page.Title = "ERP Module :: Invoice Entry";
            HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Link_Master"));
            li.Attributes.Add("class", "droplink active open");
        }

        Load_Data();

    }
    private void Load_Data()
    {
        string query = "";
        DataTable DT = new DataTable();
        query = "Select Job_No,Invoice_No,Invoice_Date,Customer_Name from Main WHERE Ccode='"+ SessionCcode +"' and Lcode='"+ SessionLcode +"' order by Invoice_No DESC";
        DT = objdata.RptEmployeeMultipleDetails(query);
        Repeater1.DataSource = DT;
        Repeater1.DataBind();
        
    }

    

    protected void GridEditClick(object sender, CommandEventArgs e)
    {
        string query = "";
        bool ErrFlag = false;

        DataTable dtdpurchase = new DataTable();
        query = "select * from Main where Invoice_No='" + e.CommandName.ToString() + "'and  Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";
        dtdpurchase = objdata.RptEmployeeMultipleDetails(query);
        //Response.Redirect("InvoiceSub.aspx");
        string status = dtdpurchase.Rows[0]["SO_Status"].ToString();

        if (status == "" || status == "0")
        {
            string Enquiry_No_Str = e.CommandName.ToString();
            Session.Remove("Invoice_Code");
            Session["Invoice_Code"] = Enquiry_No_Str;
            Response.Redirect("InvoiceSub.aspx");
        }
        else
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Sorry Invoice Approved..');", true);
        }

    }
    protected void GridDeleteClick(object sender, CommandEventArgs e)
    {
        string query = "";

        //User Rights Check Start
        bool ErrFlag = false;
        bool Rights_Check = false;

        //Check With Already Approved Start
        DataTable DT_Check = new DataTable();
        query = "Select * from Main where Invoice_No='"+e.CommandName.ToString()+ "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";
        DT_Check = objdata.RptEmployeeMultipleDetails(query);
        //if (DT_Check.Rows.Count != 0)
        //{
        //    ErrFlag = True;
        //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Do not Delete Invoice Details Already Approved..');", true);
        //}
        if (!ErrFlag)
        {
            DataTable DT = new DataTable();
            query = "Select * from Main where Invoice_No='" + e.CommandName.ToString() + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";
            DT = objdata.RptEmployeeMultipleDetails(query);
            if (DT.Rows.Count != 0)
            {
                query = "Delete from Main where Invoice_No='" + e.CommandName.ToString() + "' and  Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";
                objdata.RptEmployeeMultipleDetails(query);

                query = "Delete from Items where Invoice_No='" + e.CommandName.ToString() + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";
                objdata.RptEmployeeMultipleDetails(query);

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Invoice Details Deleted Successfully');", true);
                Load_Data();
                //Clear_All_Field();
            }
        }


        
    }
    protected void btnAdd_Click(object sender, EventArgs e)
    {
        Session.Remove("Invoice_Code");
        Response.Redirect("InvoiceSub.aspx");
    }


}
