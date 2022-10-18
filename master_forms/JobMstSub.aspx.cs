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

        bool ErrFlag = false;

        if (!IsPostBack)
        {


            Load_Customer();
            Load_Consignee();

            Page.Title = "ERP Module :: Job Master";
            HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Link_Master"));
            li.Attributes.Add("class", "droplink active open");

            if (btnSave.Text == "Save")
            {
                TransactionNoGenerate TransNO = new TransactionNoGenerate();
                //string Auto_Transaction_No = TransNO.Auto_Generate_No_Numbering_Setup(SessionCcode, SessionLcode, "Invoice", SessionFinYearVal);
                string Auto_Transaction_Nos = TransNO.Auto_Generate_No_Numbering_Setup(SessionCcode, SessionLcode, "Job Invoice", SessionFinYearVal);
                if (Auto_Transaction_Nos == "")
                {
                    ErrFlag = true;
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Auto Generate Transaction No Error... Contact Server Admin');", true);
                }
                else
                {
                    //txtinvoiceno.Text = Auto_Transaction_No;
                    txtjobno.Text = Auto_Transaction_Nos;
                }
            } 
            if (Session["JobNo"] == null)
            {
                SessionSupplierCode = "";
            }
            else
            {

                SessionSupplierCode = Session["JobNo"].ToString();
                txtjobno.Text = SessionSupplierCode.ToString();
                btnSearch_Click(sender, e);
            }


        }
    }

   
    private void Load_Customer()
    {
        
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();
            DataRow dr = null;

            SSQL = "Select Customer_Name[CustName],* from Customer ";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            ddlcustomername.DataSource = DT;

            dr = DT.NewRow();
            dr["CustName"] = "-Select-";

            DT.Rows.InsertAt(dr, 0);

            ddlcustomername.DataValueField = "CustName";
            ddlcustomername.DataTextField = "CustName";
            ddlcustomername.DataBind();

        }
        catch (Exception ex)
        {

        }
    }

    private void Load_Consignee()
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();
            DataRow dr = null;

            SSQL = "Select * from ConsigneeMst ";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            ddlconsignee.DataSource = DT;

            dr = DT.NewRow();
            dr["Consignee_Name"] = "-Select-";

            DT.Rows.InsertAt(dr, 0);

            ddlconsignee.DataValueField = "Consignee_Name";
            ddlconsignee.DataTextField = "Consignee_Name";
            ddlconsignee.DataBind();

        }
        catch (Exception ex)
        {

        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        string query = "";
        DataTable DT = new DataTable();
        query = "Select * from JobMst where  Job_No='" + txtjobno.Text + "'";
        DT = objdata.RptEmployeeMultipleDetails(query);
        if (DT.Rows.Count != 0)
        {

            txtjobno.Text = DT.Rows[0]["Job_No"].ToString();
            ddlcustomername.Text = DT.Rows[0]["Customer_Name"].ToString();
            txtaddress.Text = DT.Rows[0]["Address"].ToString();
            txtcity.Text = DT.Rows[0]["City"].ToString();
            txtplace.Text = DT.Rows[0]["Place_of_Supply"].ToString();
            txtstate.Text = DT.Rows[0]["State"].ToString();
            txtgstno.Text = DT.Rows[0]["GST_No"].ToString();
            txtpanno.Text = DT.Rows[0]["PAN_No"].ToString();
            ddlconsignee.Text = DT.Rows[0]["Consignee"].ToString();
            txtincoterms.Text = DT.Rows[0]["Inco_Terms"].ToString();
            ddlshippingmode.SelectedValue = DT.Rows[0]["Shipping_Mode"].ToString();
            txtblawbno.Text = DT.Rows[0]["BL_AWB_No"].ToString();
            txtmblawbdate.Text = DT.Rows[0]["MBL_AWB_Date"].ToString();
            txtcarrier.Text = DT.Rows[0]["Carrier"].ToString();
            txtsbno.Text = DT.Rows[0]["SB_No"].ToString();
            txtsbnodate.Text = DT.Rows[0]["SB_No_Date"].ToString();
            txtpackages.Text = DT.Rows[0]["Packages"].ToString();
            txtvolume.Text = DT.Rows[0]["Volume"].ToString();
            txtnetweight.Text = DT.Rows[0]["Net_Weight"].ToString();
            txtgrossweight.Text = DT.Rows[0]["Gross_Weight"].ToString();
            txtvessel.Text = DT.Rows[0]["Vessel_Voy"].ToString();
            txtnoofcontainer.Text = DT.Rows[0]["No_of_Container"].ToString();
            txtcontainerno.Text = DT.Rows[0]["Container_No"].ToString();
            txtloadingport.Text = DT.Rows[0]["Loading_Port"].ToString();
            txtdestination.Text = DT.Rows[0]["Destination"].ToString();
            ddlshipmentscope.SelectedItem.Text = DT.Rows[0]["Shipment_Scope"].ToString();
            txtcommodity.Text = DT.Rows[0]["Commodity"].ToString();
            txtcustinvno.Text = DT.Rows[0]["Cust_Inv_No"].ToString();

            btnSave.Text = "Update";
        }
        else
        {
            
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            string query = "";
            DataTable DT = new DataTable();
            string SaveMode = "Insert";

            //User Rights Check Start
            bool ErrFlag = false;

            if (ddlcustomername.SelectedItem.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "SaveMsgAlert('Enter the Customer Type Name...');", true);
            }
            else if (txtcustinvno.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "SaveMsgAlert('Enter the Customer Invoice No Details...');", true);
            }
            else if (txtplace.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "SaveMsgAlert('Enter the Place of Supply Details...');", true);
            }
            else if (txtmblawbdate.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "SaveMsgAlert('Enter the MBL Date...');", true);

            }
            else if (txtincoterms.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "SaveMsgAlert('Enter the Inco Terms Details...');", true);
            }
            else if (txtcommodity.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "SaveMsgAlert('Enter the Commodity Details...');", true);
            }
            else if (txtblawbno.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "SaveMsgAlert('Enter the BL/AWB No...');", true);

            }
            else if (txtcarrier.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "SaveMsgAlert('Enter the Carrier Details...');", true);
            }
            else if (txtsbno.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "SaveMsgAlert('Enter the Shipping Bill No Details...');", true);
            }
            else if (txtsbnodate.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "SaveMsgAlert('Enter the Shipping Bill Date...');", true);

            }
            else if (txtcarrier.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "SaveMsgAlert('Enter the Carrier Details...');", true);
            }
            else if (txtpackages.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "SaveMsgAlert('Enter the Package Details...');", true);
            }
            else if (txtvolume.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "SaveMsgAlert('Enter the Volume Details...');", true);

            }
            else if (txtnetweight.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "SaveMsgAlert('Enter the NetWeight Details...');", true);
            }
            else if (txtgrossweight.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "SaveMsgAlert('Enter the Gross Weight Details...');", true);
            }
            else if (txtvessel.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "SaveMsgAlert('Enter the Vessel Details...');", true);

            }
            else if (txtnoofcontainer.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "SaveMsgAlert('Enter the No of container Details...');", true);
            }
            else if (txtcontainerno.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "SaveMsgAlert('Enter the Container No Details...');", true);
            }
            else if (txtloadingport.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "SaveMsgAlert('Enter the Loading Port Details...');", true);

            }
            else if (txtdestination.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "SaveMsgAlert('Enter the Destination Details...');", true);

            }
            else if (ddlshippingmode.SelectedValue == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "SaveMsgAlert('Select the Shipping Mode..');", true);
            }
            else if (ddlshipmentscope.SelectedValue == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "SaveMsgAlert('Select the Shipment Scope details..');", true);
            }

            if (!ErrFlag)
            {
                query = "Select * from JobMst where Job_No='" + txtjobno.Text + "'";
                DT = objdata.RptEmployeeMultipleDetails(query);
                if (DT.Rows.Count != 0)
                {
                    SaveMode = "Update";
                    query = "Delete from JobMst where  Job_No='" + txtjobno.Text + "'";
                    objdata.RptEmployeeMultipleDetails(query);
                }
                if (SaveMode == "Error")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Job Details Already Exisits');", true);
                }
                else
                {
                    //Insert Compnay Details
                    query = "Insert into JobMst(Ccode,Lcode,Job_No,Customer_Name,Address,City,Place_of_Supply,State,GST_No,PAN_No,";
                    query = query + "Consignee,Inco_Terms,Shipping_Mode,Commodity,BL_AWB_No,MBL_AWB_Date,Carrier,SB_No,SB_No_Date,Packages,";
                    query = query + "Volume,Net_Weight,Gross_Weight,Vessel_Voy,No_of_Container,Container_No,Loading_Port,Destination,Shipment_Scope,Cust_Inv_No)";
                    query = query + "Values('" + SessionCcode + "','" + SessionLcode + "','" + txtjobno.Text + "','" + ddlcustomername.SelectedItem.Text + "','" + txtaddress.Text + "','" + txtcity.Text + "',";
                    query = query + " '" + txtplace.Text + "','" + txtstate.Text + "','" + txtgstno.Text + "','" + txtpanno.Text + "','" + ddlconsignee.SelectedItem.Text + "','" + txtincoterms.Text + "','" + ddlshippingmode.SelectedItem.Text + "',";
                    query = query + "'" + txtcommodity.Text + "','" + txtblawbno.Text + "','" + txtmblawbdate.Text + "','" + txtcarrier.Text + "','" + txtsbno.Text + "','" + txtsbnodate.Text + "','" + txtpackages.Text + "',";
                    query = query + "'" + txtvolume.Text + "','" + txtnetweight.Text + "','" + txtgrossweight.Text + "','" + txtvessel.Text + "','" + txtnoofcontainer.Text + "','" + txtcontainerno.Text + "',";
                    query = query + "'" + txtloadingport.Text + "','" + txtdestination.Text + "','" + ddlshipmentscope.SelectedItem.Text + "','" + txtcustinvno.Text + "')";

                    objdata.RptEmployeeMultipleDetails(query);


                    if (btnSave.Text == "Save")
                    {
                        TransactionNoGenerate TransNO = new TransactionNoGenerate();
                        string Auto_Transaction_No = TransNO.Auto_Generate_No_Numbering_Setup_Update(SessionCcode, SessionLcode, "Job Invoice", SessionFinYearVal);
                        if (Auto_Transaction_No == "")
                        {
                            ErrFlag = true;
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Auto Generate Transaction No Error... Contact Server Admin');", true);
                        }
                        else
                        {
                            txtjobno.Text = Auto_Transaction_No;
                        }


                        
                    }

                    //Load_Data();
                    if (SaveMode == "Insert")
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Job Details Saved Successfully');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Job Details Updated Successfully');", true);
                    }


                    btnSave.Text = "Update";
                    //Response.Redirect("JobMstMain.aspx");

                }   
            }
            Response.Redirect("JobMstMain.aspx");
        }
        catch(Exception ex)
        {

        }
    }

    protected void GridEditClick(object sender, CommandEventArgs e)
    {
        string query = "";
        DataTable DT = new DataTable();
        query = "Select *  from JobMst where Job_No='" + e.CommandName.ToString() + "'";
        DT = objdata.RptEmployeeMultipleDetails(query);
        if (DT.Rows.Count != 0)
        {
            txtjobno.Text = DT.Rows[0]["Job_No"].ToString();
            ddlcustomername.SelectedItem.Text = DT.Rows[0]["Customer_Name"].ToString();
            txtaddress.Text = DT.Rows[0]["Address"].ToString();
            txtcity.Text = DT.Rows[0]["City"].ToString();
            txtplace.Text = DT.Rows[0]["Place_of_Supply"].ToString();
            txtstate.Text = DT.Rows[0]["State"].ToString();
            txtgstno.Text = DT.Rows[0]["GST_No"].ToString();
            txtpanno.Text = DT.Rows[0]["PAN_No"].ToString();
            ddlconsignee.SelectedItem.Text = DT.Rows[0]["Consignee"].ToString();
            txtincoterms.Text = DT.Rows[0]["Inco_Terms"].ToString();
            ddlshippingmode.SelectedItem.Text = DT.Rows[0]["Shipping_Mode"].ToString();
            txtcommodity.Text = DT.Rows[0]["Commodity"].ToString();
            txtblawbno.Text = DT.Rows[0]["BL_AWB_No"].ToString();
            txtmblawbdate.Text = DT.Rows[0]["MBL_AWB_Date"].ToString();
            txtcarrier.Text = DT.Rows[0]["Carrier"].ToString();
            txtsbno.Text = DT.Rows[0]["SB_No"].ToString();
            txtsbnodate.Text = DT.Rows[0]["SB_No_Date"].ToString();
            txtpackages.Text = DT.Rows[0]["Packages"].ToString();
            txtvolume.Text = DT.Rows[0]["Volume"].ToString();
            txtnetweight.Text = DT.Rows[0]["Net_Weight"].ToString();
            txtgrossweight.Text = DT.Rows[0]["Gross_Weight"].ToString();
            txtvessel.Text = DT.Rows[0]["Vessel_Voy"].ToString();
            txtnoofcontainer.Text = DT.Rows[0]["No_of_Container"].ToString();
            txtcontainerno.Text = DT.Rows[0]["Container_No"].ToString();
            txtloadingport.Text = DT.Rows[0]["Loading_Port"].ToString();
            txtdestination.Text = DT.Rows[0]["Destination"].ToString();
            ddlshipmentscope.SelectedItem.Text = DT.Rows[0]["Shipment_Scope"].ToString();
            txtcustinvno.Text = DT.Rows[0]["Cust_Inv_No"].ToString();
        }
    }

    protected void GridDeleteClick(object sender, CommandEventArgs e)
    {
        string query = "";
        DataTable DT = new DataTable();
        query = "Delete from JobMst where Job_No='" + e.CommandName.ToString() + "'";
        DT = objdata.RptEmployeeMultipleDetails(query);
        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Job Details Deleted Successfully');", true);
        
    }

    protected void ddlcustomername_SelectedIndexChanged(object sender, EventArgs e)
    {
        string SSQL = "";
        DataTable DT = new DataTable();

        SSQL = "Select * from Customer where Customer_Name='" + ddlcustomername.SelectedValue + "'";

        DT = objdata.RptEmployeeMultipleDetails(SSQL);

        txtaddress.Text = DT.Rows[0]["Address"].ToString();
        txtcity.Text = DT.Rows[0]["City"].ToString();
        txtplace.Text = DT.Rows[0]["Place_of_Supply"].ToString();
        txtstate.Text = DT.Rows[0]["State"].ToString();
        txtgstno.Text = DT.Rows[0]["GST_No"].ToString();
        txtpanno.Text = DT.Rows[0]["PAN_No"].ToString();
    }


    protected void ddlconsignee_SelectedIndexChanged(object sender, EventArgs e)
    {
        string SSQL = "";
        DataTable DT = new DataTable();

        SSQL = "Select Consignee_Name from ConsigneeMst where Consignee_Name ='" + ddlconsignee.SelectedValue + "'";
        DT = objdata.RptEmployeeMultipleDetails(SSQL);

    }

    void Clear()
    {
        
        ddlcustomername.SelectedItem.Text = "";
        txtaddress.Text = "";
        txtcity.Text = "";
        txtplace.Text = "";
        txtstate.Text = "";
        txtpanno.Text = "";
        txtgstno.Text = "";
        ddlconsignee.SelectedItem.Text = "";
        txtincoterms.Text = "";
        ddlshippingmode.SelectedItem.Text = "";
        txtcommodity.Text = "";
        txtblawbno.Text = "";
        txtmblawbdate.Text = "";
        txtcarrier.Text = "";
        txtsbno.Text = "";
        txtsbnodate.Text = "";
        txtpackages.Text = "";
        txtvolume.Text = "";
        txtnetweight.Text = "";
        txtgrossweight.Text = "";
        txtvessel.Text = "";
        txtnoofcontainer.Text = "";
        txtcontainerno.Text = "";
        txtloadingport.Text = "";
        txtdestination.Text = "";
        ddlshipmentscope.SelectedItem.Text = "";
        txtcustinvno.Text = "";

    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        //Clear();
        Response.Redirect("JobMstMain.aspx");
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        Clear();
       
    }
}
