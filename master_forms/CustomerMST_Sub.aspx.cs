using System;
using System.Collections.Generic;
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

public partial class master_forms_Customer : System.Web.UI.Page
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
            Page.Title = "ERP Module :: Customer Master";
            HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Link_Master"));
            li.Attributes.Add("class", "droplink active open");

            Load_State();

            if (Session["CustomerName"] == null)
            {
                SessionSupplierCode = "";
            }
            else
            {

                SessionSupplierCode = Session["CustomerName"].ToString();
                txtcustomername.Text = SessionSupplierCode.ToString();
                btnSearch_Click(sender, e);
            }
        }

           
    }

    private void Load_State()
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();
            DataRow dr = null;

            SSQL = "Select State from MstState ";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            ddlstate.DataSource = DT;

            dr = DT.NewRow();
            dr["State"] = "-Select-";

            DT.Rows.InsertAt(dr, 0);

            ddlstate.DataValueField = "State";
            ddlstate.DataTextField = "State";
            ddlstate.DataBind();

        }
        catch (Exception ex)
        {

        }
    }

        ////private void Load_RandomID()
        ////{
        ////    string query = "";
        ////    DataTable DT = new DataTable();
        ////    string DeptCode = "";
        ////    Decimal DeptCode_Dec = 0;
        ////    query = "Select MAX(CAST(SuppCode AS int)) AS SuppCode from MstSupplier where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
        ////    DT = objdata.RptEmployeeMultipleDetails(query);

        ////    if (DT.Rows.Count != 0)
        ////    {
        ////        DeptCode = DT.Rows[0]["SuppCode"].ToString();
        ////        if (DeptCode != "")
        ////        {
        ////            DeptCode_Dec = Convert.ToDecimal(DeptCode) + 1;
        ////        }
        ////        else
        ////        {
        ////            DeptCode_Dec = 1;
        ////        }

        ////        txtSupplierCode.Text = DeptCode_Dec.ToString();

        ////    }
        ////    else
        ////    {
        ////        txtSupplierCode.Text = "1";
        ////    }
        ////}

    protected void btnSave_Click(object sender, EventArgs e)
    {
        string query = "";
        DataTable DT = new DataTable();
        string SaveMode = "Insert";

        //User Rights Check Start
        bool ErrFlag = false;

        if (txtcustomername.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "SaveMsgAlert('Enter the Customer Name...');", true);
        }
        else if (txtAddress.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "SaveMsgAlert('Enter the Address Details...');", true);
        }
        else if (txtcity.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "SaveMsgAlert('Enter the City Details...');", true);
        }



        if (!ErrFlag)
        {
            query = "Select * from Customer where Customer_Name='" + txtcustomername.Text + "'";
            DT = objdata.RptEmployeeMultipleDetails(query);
            if (DT.Rows.Count != 0)
            {
                if (btnSave.Text == "Update")
                {
                    SaveMode = "Update";
                    query = "Delete from Customer where Customer_Name='" + txtcustomername.Text + "'";
                    objdata.RptEmployeeMultipleDetails(query);
                }
                else
                {
                    SaveMode = "Error";
                }
            }
            if (SaveMode != "Error")
            {
                //int ActiveMode = 0;
                //if (RdpActiveMode.SelectedValue == "1")
                //{
                //    ActiveMode = 1;
                //}
                //else
                //{
                //    ActiveMode = 2;
                //}
                //Insert Compnay Details
                query = "Insert Into Customer(Customer_Name,Address,City,Pincode,State,";
                query = query + " Country,Pan_No,Gst_No,Ccode,Lcode) Values ('" + txtcustomername.Text + "',";
                query = query + " '" + txtAddress.Text + "','" + txtcity.Text + "',";
                query = query + "'" + txtPincode.Text + "','" + ddlstate.SelectedItem.Text + "','" + ddlcountry.SelectedItem.Text + "','" + txtpanno.Text + "',";
                query = query + "'" + txtgstno.Text + "','"+SessionCcode+"','"+SessionLcode+"')";
                objdata.RptEmployeeMultipleDetails(query);

                if (SaveMode == "Insert")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Customer Details Saved Successfully');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Customer Details Updated Successfully');", true);
                }

                //Load_Data();
                Clear_All_Field();
                btnSave.Text = "Save";

            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Customer Details Already Exisits');", true);
            }
        }

        Response.Redirect("CustomerMST_Main.aspx");

    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        Clear_All_Field();
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("CustomerMST_Main.aspx");
    }
    private void Clear_All_Field()
    {
        txtcustomername.Text = ""; txtAddress.Text = "";
        txtcity.Text = ""; txtPincode.Text = ""; ddlstate.SelectedItem.Text = ""; ddlcountry.SelectedItem.Text = "";
        txtpanno.Text = ""; txtgstno.Text = "";
        btnSave.Text = "Save";
     }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        string query = "";
        DataTable DT = new DataTable();
        query = "Select * from Customer where Customer_Name='" + txtcustomername.Text + "'";
        DT = objdata.RptEmployeeMultipleDetails(query);
        if (DT.Rows.Count != 0)
        {
            txtcustomername.Text = DT.Rows[0]["Customer_Name"].ToString();
            txtAddress.Text = DT.Rows[0]["Address"].ToString();
            txtcity.Text = DT.Rows[0]["City"].ToString();
            txtPincode.Text = DT.Rows[0]["Pincode"].ToString();
            ddlstate.SelectedItem.Text = DT.Rows[0]["State"].ToString();
            ddlcountry.SelectedItem.Text = DT.Rows[0]["Country"].ToString();
            txtpanno.Text = DT.Rows[0]["PAN_No"].ToString();
            txtgstno.Text = DT.Rows[0]["GST_No"].ToString();
            
            btnSave.Text = "Update";
        }
        else
        {
            Clear_All_Field();
        }
    }

    ////private void Load_Data()
    ////{
    ////    string query = "";
    ////    DataTable DT = new DataTable();
    ////    query = "Select SuppName,City,(Mobile_Code + '-' + MobileNo) as MobileNo_Join,TinNo,CstNo,SuppCode from MstSupplier where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
    ////    DT = objdata.RptEmployeeMultipleDetails(query);
    ////    Repeater1.DataSource = DT;
    ////    Repeater1.DataBind();

    ////}

   
    protected void GridDeleteClick(object sender, CommandEventArgs e)
    {
        string query = "";

        //User Rights Check Start
        bool ErrFlag = false;
        bool Rights_Check = false;

        Rights_Check = CommonClass_Function.DeleteRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "5", "Supplier Master");
        if (Rights_Check == false)
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('You do not have Rights to Delete New Supplier..');", true);
        }
        //User Rights Check End

        if (!ErrFlag)
        {
            //DataTable DTBlanket = new DataTable();
            //query = "select Supp_Code,Supp_Name from Blanket_Purchase_Order_Main where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' and Supp_Code='" + e.CommandName.ToString() + "'";
            //DTBlanket = objdata.RptEmployeeMultipleDetails(query);
            //if (DTBlanket.Rows.Count > 0)
            //{
            //    ErrFlag = false;
            //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Supplier Available in Blanket Purchase Order Table');", true);

            //}


            //DataTable DTGatePassIN = new DataTable();
            //query = "select Supp_Code,Supp_Name from GatePass_IN_Main where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' and Supp_Code='" + e.CommandName.ToString() + "'";
            //DTGatePassIN = objdata.RptEmployeeMultipleDetails(query);
            //if (DTGatePassIN.Rows.Count > 0)
            //{
            //    ErrFlag = false;
            //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Supplier Available in Gate Pass In Table');", true);

            //}


            //DataTable DTGatePassOut = new DataTable();
            //query = "select Supp_Code,Supp_Name from GatePass_Out_Main where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' and Supp_Code='" + e.CommandName.ToString() + "'";
            //DTGatePassOut = objdata.RptEmployeeMultipleDetails(query);
            //if (DTGatePassOut.Rows.Count > 0)
            //{
            //    ErrFlag = false;
            //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Supplier Available in Gate Pass Out Table');", true);

            //}


            //DataTable DTGeneralPurchaseOrder = new DataTable();
            //query = "select Supp_Code,Supp_Name from General_Purchase_Order_Main where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' and Supp_Code='" + e.CommandName.ToString() + "'";
            //DTGeneralPurchaseOrder = objdata.RptEmployeeMultipleDetails(query);
            //if (DTGeneralPurchaseOrder.Rows.Count > 0)
            //{
            //    ErrFlag = false;
            //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Supplier Available in General Purchase Order Main');", true);

            //}


            //DataTable DTPurEnqMain = new DataTable();
            //query = "select SuppCode1,SuppCode2,SuppCode3,SuppCode4,SuppCode5 from Pur_Enq_Main where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' and (SuppCode1='" + e.CommandName.ToString() + "' or SuppCode2='" + e.CommandName.ToString() + "' or SuppCode3='" + e.CommandName.ToString() + "' or SuppCode4='" + e.CommandName.ToString() + "' or SuppCode5='" + e.CommandName.ToString() + "')";
            //DTPurEnqMain = objdata.RptEmployeeMultipleDetails(query);
            //if (DTPurEnqMain.Rows.Count > 0)
            //{
            //    ErrFlag = false;
            //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Supplier Available in Purchase Enquiry');", true);

            //}

            //DataTable DTPurOrderReceiptMain = new DataTable();
            //query = "select Supp_Code,Supp_Name from Pur_Order_Receipt_Main where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' and Supp_Code='" + e.CommandName.ToString() + "'";
            //DTPurOrderReceiptMain = objdata.RptEmployeeMultipleDetails(query);
            //if (DTPurOrderReceiptMain.Rows.Count > 0)
            //{
            //    ErrFlag = false;
            //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Supplier Available in Purchase Order Receipt');", true);

            //}


            //DataTable DTPurReturnMain = new DataTable();
            //query = "select Supp_Code,Supp_Name from Purc_Return_Main where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' and Supp_Code='" + e.CommandName.ToString() + "'";
            //DTPurReturnMain = objdata.RptEmployeeMultipleDetails(query);
            //if (DTPurReturnMain.Rows.Count > 0)
            //{
            //    ErrFlag = false;
            //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Supplier Available in Purchase Return');", true);

            //}

            //DataTable DTStdPurchaseOrder = new DataTable();
            //query = "select Supp_Code,Supp_Name from Std_Purchase_Order_Main where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' and Supp_Code='" + e.CommandName.ToString() + "'";
            //DTStdPurchaseOrder = objdata.RptEmployeeMultipleDetails(query);
            //if (DTStdPurchaseOrder.Rows.Count > 0)
            //{
            //    ErrFlag = false;
            //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Supplier Available in Standard Purchase Order');", true);

            //}




            //DataTable DTStdPurchaseOrderMain = new DataTable();
            //query = "select Supp_Code,Supp_Name from Std_Purchase_Order_Main where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' and Supp_Code='" + e.CommandName.ToString() + "'";
            //DTStdPurchaseOrderMain = objdata.RptEmployeeMultipleDetails(query);
            //if (DTStdPurchaseOrderMain.Rows.Count > 0)
            //{
            //    ErrFlag = false;
            //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Supplier Available in Standard Purchase Order');", true);

            //}


            //DataTable DTStockLedgerAll = new DataTable();
            //query = "select Supp_Code,Supp_Name from Stock_Ledger_All where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' and Supp_Code='" + e.CommandName.ToString() + "'";
            //DTStockLedgerAll = objdata.RptEmployeeMultipleDetails(query);
            //if (DTStockLedgerAll.Rows.Count > 0)
            //{
            //    ErrFlag = false;
            //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Supplier Available in Stock Ledger');", true);

            //}


            //DataTable DTStockTransLedger = new DataTable();
            //query = "select Supp_Code,Supp_Name from Stock_Transaction_Ledger where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' and Supp_Code='" + e.CommandName.ToString() + "'";
            //DTStockTransLedger = objdata.RptEmployeeMultipleDetails(query);
            //if (DTStockTransLedger.Rows.Count > 0)
            //{
            //    ErrFlag = false;
            //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Supplier Available in Stock Trans Ledger');", true);

            //}


            //DataTable DTSuppOutMain = new DataTable();
            //query = "select SuppCode,SuppName from Supp_Qut_Main where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' and SuppCode='" + e.CommandName.ToString() + "'";
            //DTSuppOutMain = objdata.RptEmployeeMultipleDetails(query);
            //if (DTSuppOutMain.Rows.Count > 0)
            //{
            //    ErrFlag = false;
            //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Supplier Available in Supplier Out');", true);

            //}


            //DataTable DTUnplannedReceiptMain = new DataTable();
            //query = "select Supp_Code,Supp_Name from Unplanned_Receipt_Main where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' and Supp_Code='" + e.CommandName.ToString() + "'";
            //DTUnplannedReceiptMain = objdata.RptEmployeeMultipleDetails(query);
            //if (DTUnplannedReceiptMain.Rows.Count > 0)
            //{
            //    ErrFlag = false;
            //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Supplier Available in UnPlanned Receipt Main ');", true);

            //}

            if (ErrFlag == true)
            {
                DataTable DT = new DataTable();
                query = "Select * from Customer where Customer_Name='" + e.CommandName.ToString() + "'";
                DT = objdata.RptEmployeeMultipleDetails(query);
                if (DT.Rows.Count != 0)
                {
                    query = "Delete from Customer Customer_Name='" + e.CommandName.ToString() + "'";
                    objdata.RptEmployeeMultipleDetails(query);
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Customer Details Deleted Successfully');", true);
                    //Load_Data();
                    Clear_All_Field();
                }
            }
        }
    }
}

