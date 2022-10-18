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


public partial class Reports_Rpt_Spares : System.Web.UI.Page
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
            Page.Title = "ERP Module :: Spares Report";
            HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Link_RptStock"));
            li.Attributes.Add("class", "droplink active open");

            Department_Name_Load();
            Supplier_Name_Load();
            Item_Name_Load();
            Transaction_No_Load();
        }
    }

    private void Department_Name_Load()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        txtDeptName.Items.Clear();
        query = "Select * from MstDepartment where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        txtDeptName.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["DeptName"] = "-Select-";
        dr["DeptCode"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        txtDeptName.DataTextField = "DeptName";
        txtDeptName.DataValueField = "DeptCode";
        txtDeptName.DataBind();
    }

    private void Supplier_Name_Load()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        txtcustomername.Items.Clear();
        query = "Select * from MstSupplier where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        txtcustomername.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["SuppCode"] = "-Select-";
        dr["SuppName"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        txtcustomername.DataTextField = "SuppName";
        txtcustomername.DataValueField = "SuppCode";
        txtcustomername.DataBind();
    }

    private void Item_Name_Load()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        txtItemName.Items.Clear();
        query = "Select * from MstItemMaster where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        txtItemName.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["ItemCode"] = "-Select-";
        dr["ItemShortName"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        txtItemName.DataTextField = "ItemShortName";
        txtItemName.DataValueField = "ItemCode";
        txtItemName.DataBind();
    }

    private void Transaction_No_Load()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        txtTransNo.Items.Clear();
        query = "Select * from Spares_Receipt_Main where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        txtTransNo.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["Recp_No"] = "-Select-";
        dr["Recp_No"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        txtTransNo.DataTextField = "Recp_No";
        txtTransNo.DataValueField = "Recp_No";
        txtTransNo.DataBind();
    }
    protected void btnReport_Click(object sender, EventArgs e)
    {
        string RptName = "Spares Receipt Details Report";
        string TransNo;
        string SuppCode;
        string DeptCode;

        string VarietyCode;

        if (txtTransNo.SelectedItem.Text != "-Select-")
        {
            TransNo = txtTransNo.SelectedItem.Text;
        }
        else
        {
            TransNo = "";
        }
        if (txtcustomername.SelectedItem.Text != "-Select-")
        {
            SuppCode = txtcustomername.SelectedValue;

        }
        else
        {
            SuppCode = "";

        }

        if (txtDeptName.SelectedItem.Text != "-Select-")
        {
            DeptCode = txtDeptName.SelectedValue;
        }
        else
        {
            DeptCode = "";
        }

        if (txtItemName.SelectedItem.Text != "-Select-")
        {
            VarietyCode = txtItemName.SelectedValue;
        }
        else
        {
            VarietyCode = "";
        }


        ResponseHelper.Redirect("ReportDisplay.aspx?SuppCode=" + SuppCode + "&TransNo=" + TransNo + "&DeptCode=" + DeptCode + "&VarietyCode=" + VarietyCode + "&FromDate=" + txtFromDate.Text + "&ToDate=" + txtToDate.Text + "&ReportName=" + RptName, "_blank", "");

    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        txtTransNo.SelectedValue = "-Select-";
        txtcustomername.SelectedValue = "-Select-";
        txtDeptName.SelectedValue = "-Select-";
        txtItemName.SelectedValue = "-Select-";
        txtFromDate.Text = ""; txtToDate.Text = "";
    }
    protected void btnSlip_Click(object sender, EventArgs e)
    {
        string RptName = "Spares Receipt Slip Report";
        string TransNo;
        string SuppCode;
        string DeptCode;

        string VarietyCode;

        if (txtTransNo.SelectedItem.Text != "-Select-")
        {
            TransNo = txtTransNo.SelectedItem.Text;
        }
        else
        {
            TransNo = "";
        }
        if (txtcustomername.SelectedItem.Text != "-Select-")
        {
            SuppCode = txtcustomername.SelectedValue;

        }
        else
        {
            SuppCode = "";

        }

        if (txtDeptName.SelectedItem.Text != "-Select-")
        {
            DeptCode = txtDeptName.SelectedValue;
        }
        else
        {
            DeptCode = "";
        }

        if (txtItemName.SelectedItem.Text != "-Select-")
        {
            VarietyCode = txtItemName.SelectedValue;
        }
        else
        {
            VarietyCode = "";
        }


        ResponseHelper.Redirect("ReportDisplay.aspx?SuppCode=" + SuppCode + "&TransNo=" + TransNo + "&DeptCode=" + DeptCode + "&VarietyCode=" + VarietyCode + "&FromDate=" + txtFromDate.Text + "&ToDate=" + txtToDate.Text + "&ReportName=" + RptName, "_blank", "");

    }
}
