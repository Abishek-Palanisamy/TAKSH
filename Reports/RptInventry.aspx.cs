using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using Altius.BusinessAccessLayer.BALDataAccess;
public partial class Reports_RptInventry : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    TransactionNoGenerate CommonClass_Function = new TransactionNoGenerate();
    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionEnquiryNo;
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
            Page.Title = "ERP Module :: Invoice Report";
            HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Link_RptStock"));
            li.Attributes.Add("class", "droplink active open");


            //Lot_No_Load();
            Transaction_No_Load();
        }
    }
    private void Transaction_No_Load()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        txtinvoiceno.Items.Clear();
        query = "Select * from Main ORDER BY Invoice_No DESC";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        txtinvoiceno.DataSource = dtdsupp;
        txttaxinvoice.DataSource = dtdsupp;
        txtbos.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["Invoice_No"] = "-Select-";
        dr["Invoice_No"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        txtinvoiceno.DataTextField = "Invoice_No";
        txtinvoiceno.DataValueField = "Invoice_No";
        txtinvoiceno.DataBind();
        txttaxinvoice.DataTextField = "Invoice_No";
        txttaxinvoice.DataValueField = "Invoice_No";
        txttaxinvoice.DataBind();
        txtbos.DataTextField = "Invoice_No";
        txtbos.DataValueField = "Invoice_No";
        txtbos.DataBind();
    }

    //private void Lot_No_Load()
    //{
    //    string query = "";
    //    DataTable dtdsupp = new DataTable();
    //    ddlCustName.Items.Clear();
    //    query = "Select SuppCode,SuppName from MstSupplier where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
    //    dtdsupp = objdata.RptEmployeeMultipleDetails(query);
    //    ddlCustName.DataSource = dtdsupp;
    //    DataRow dr = dtdsupp.NewRow();
    //    dr["SuppCode"] = "-Select-";
    //    dr["SuppName"] = "-Select-";
    //    dtdsupp.Rows.InsertAt(dr, 0);
    //    ddlCustName.DataTextField = "SuppName";
    //    ddlCustName.DataValueField = "SuppCode";
    //    ddlCustName.DataBind();
    //} `               

    protected void btnReport_Click(object sender, EventArgs e)
    {
        string RptName = "Invoice Details Report";
        //string InvoiceNo = "";
        //string LotNo,CustNo;
        bool ErrFlag = false;


        if (txtinvoiceno.SelectedItem.Text == "-Select-")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Invoice No..');", true);
        }
        if (!ErrFlag)
        {
            ResponseHelper.Redirect("ReportDisplay.aspx?TransNo=" + txtinvoiceno.SelectedItem.Text +  "&ReportName=" + RptName, "_blank", "");
        }
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        //txtFromDate.Text = "";
        //txtToDate.Text = "";
        //ddlCustName.SelectedValue = "-Select-";
        txtinvoiceno.SelectedValue = "-Select-";
    }

    protected void btnTaxInvoice_Click(object sender, EventArgs e)
    {
        string RptName = "Tax Invoice Report";
        //string InvoiceNo = "";
        //string LotNo,CustNo;
        bool ErrFlag = false;


        if (txttaxinvoice.SelectedItem.Text == "-Select-")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Invoice No..');", true);
        }
        if (!ErrFlag)
        {
            ResponseHelper.Redirect("ReportDisplay.aspx?TransNo=" + txttaxinvoice.SelectedItem.Text + "&ReportName=" + RptName, "_blank", "");
        }
    }

    protected void btncance_Click(object sender, EventArgs e)
    {
        //txtFromDate.Text = "";
        //txtToDate.Text = "";
        //ddlCustName.SelectedValue = "-Select-";
        txttaxinvoice.SelectedValue = "-Select-";
    }

    protected void btnbos_Click(object sender, EventArgs e)
    {
        string RptName = "Bill of Supply Report";
        //string InvoiceNo = "";
        //string LotNo,CustNo;
        bool ErrFlag = false;


        if (txtbos.SelectedItem.Text == "-Select-")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Invoice No..');", true);
        }
        if (!ErrFlag)
        {
            ResponseHelper.Redirect("ReportDisplay.aspx?TransNo=" + txtbos.SelectedItem.Text + "&ReportName=" + RptName, "_blank", "");
        }
    }

    protected void btncanc_Click(object sender, EventArgs e)
    {
        //txtFromDate.Text = "";
        //txtToDate.Text = "";
        //ddlCustName.SelectedValue = "-Select-";
        txtbos.SelectedValue = "-Select-";
    }


    
}
