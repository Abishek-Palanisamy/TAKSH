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
public partial class master_forms_Consignee : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    TransactionNoGenerate CommonClass_Function = new TransactionNoGenerate();
    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionSupplierCode;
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

        if (!IsPostBack)
        {
            Page.Title = "ERP Module :: Consignee Master";
            HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Link_Master"));
            li.Attributes.Add("class", "droplink active open");

            if (Session["Consignee"] == null)
            {
                SessionSupplierCode = "";
            }
            else
            {

                SessionSupplierCode = Session["Consignee"].ToString();
                txtconsignee.Text = SessionSupplierCode.ToString();
                btnSearch_Click(sender, e);
            }

        }

    }

    void Clear()
    {
        txtconsignee.Text = "";
        txtStdCode.Text = "";
        txttelno.Text = "";
        txtmobileno.Text = "";
        txtaddress.Text = "";
        txtmailid.Text = "";
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        string query = "";
        DataTable DT = new DataTable();
        query = "Select * from ConsigneeMst where  Consignee_Name='" + txtconsignee.Text + "'";
        DT = objdata.RptEmployeeMultipleDetails(query);
        if (DT.Rows.Count != 0)
        {
            
            txtconsignee.Text = DT.Rows[0]["Consignee_Name"].ToString();
            txtStdCode.Text = DT.Rows[0]["Std_Code"].ToString();
            txttelno.Text = DT.Rows[0]["Tel_No"].ToString();
            txtmblCode.Text = DT.Rows[0]["Mbl_Code"].ToString();
            txtmobileno.Text = DT.Rows[0]["Mobile_No"].ToString();
            txtaddress.Text = DT.Rows[0]["Address"].ToString();
            txtmailid.Text = DT.Rows[0]["Mail_Id"].ToString();

           
            btnSave.Text = "Update";
        }
        else
        {
            //Clear_All_Field();
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        string query = "";
        DataTable DT = new DataTable();
        string SaveMode = "Insert";

        //User Rights Check Start
        bool ErrFlag = false;
        bool Rights_Check = false;


        if (txtconsignee.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "SaveMsgAlert('Enter the Consignee Name...');", true);
        }
        else if (txtmobileno.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "SaveMsgAlert('Enter the Consignee No Details...');", true);
        }
        else if (txtaddress.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "SaveMsgAlert('Enter the Address Details...');", true);
        }

        if (!ErrFlag)
        {
            query = "Select * from ConsigneeMst where Consignee_Name='" + txtconsignee.Text + "'";
            DT = objdata.RptEmployeeMultipleDetails(query);
            if (DT.Rows.Count != 0)
            {
                SaveMode = "Update";
                query = "Delete from ConsigneeMst where  Consignee_Name='" + txtconsignee.Text + "'";
                objdata.RptEmployeeMultipleDetails(query);
            }
            if (SaveMode != "Error")
            {
                int ActiveMode = 0;

                //Insert Compnay Details
                query = "Insert Into ConsigneeMst(Consignee_Name,Std_Code,Tel_No,Mbl_Code,Mobile_No,Address,Mail_Id)";
                query = query + " Values ('" + txtconsignee.Text + "',";
                query = query + " '" + txtStdCode.Text + "','" + txttelno.Text + "','" + txtmblCode.Text + "',";
                query = query + " '" + txtmobileno.Text + "','" + txtaddress.Text + "','" + txtmailid.Text + "')";



                objdata.RptEmployeeMultipleDetails(query);
                //Load_Data();
                if (SaveMode == "Insert")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Consignee Details Saved Successfully');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Consignee Details Updated Successfully');", true);
                }


                btnSave.Text = "Save";

            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Consignee Details Already Exisits');", true);
            }
        }
        Response.Redirect("Consignee_Main.aspx");
    }

    protected void GridEditClick(object sender, CommandEventArgs e)
    {
        string query = "";
        DataTable DT = new DataTable();
        query = "Select * from ConsigneeMst where Consignee_Name='" + e.CommandName.ToString() + "'";
        DT = objdata.RptEmployeeMultipleDetails(query);
        if (DT.Rows.Count != 0)
        {
            txtconsignee.Text = DT.Rows[0]["Consignee_Name"].ToString();
            txttelno.Text = DT.Rows[0]["Tel_Phone"].ToString();
            txtmobileno.Text = DT.Rows[0]["Phone_No"].ToString();
            txtaddress.Text = DT.Rows[0]["Address"].ToString();
            txtmailid.Text = DT.Rows[0]["Mail_Id"].ToString();
        }
    }

    protected void GridDeleteClick(object sender, CommandEventArgs e)
    {
        string query = "";
        DataTable DT = new DataTable();
        query = "Delete from ConsigneeMst where Consignee='" + e.CommandName.ToString() + "'";
        DT = objdata.RptEmployeeMultipleDetails(query);
        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Consignee Details Deleted Successfully');", true);
        //Load_Data();
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("Consignee_Main.aspx");
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        Clear();
    }
}
