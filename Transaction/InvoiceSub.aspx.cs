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


public partial class InvoiceSub : System.Web.UI.Page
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
    DataTable qry_dt = new DataTable();
    DataTable dtd1 = new DataTable();
    bool EventFire = false;
    static string sum;
    static decimal Totalbale;
    string Auto_Transaction_No;
    string SessionIssue_Entry_No;
    static string ItemName;
    protected void Page_Load(object sender, EventArgs e)
    {
        BALDataAccess objdata = new BALDataAccess();
        TransactionNoGenerate CommonClass_Function = new TransactionNoGenerate();

        if (Session["UserId"] == null)
        {
            Response.Redirect("../Default.aspx");
            Response.Write("Your session expired");
        }
        //txtinvoicedate.Text = Convert.ToDateTime(DateTime.Now).ToString("dd/MM/yyyy");
        SessionCcode = Session["Ccode"].ToString();
        SessionLcode = Session["Lcode"].ToString();
        SessionUserName = Session["Usernmdisplay"].ToString();
        SessionUserID = Session["UserId"].ToString();
        SessionFinYearCode = Session["FinYearCode"].ToString();
        SessionFinYearVal = Session["FinYear"].ToString();
        //txtcgst.Text = "0.00";
        //txtcgstamt.Text = "0.00";
        //txtsgst.Text = "0.00";
        //txtsgstamt.Text = "0.00";
        //txtigst.Text = "0.00";
        //txtigstamt.Text = "0.00";
        if (!IsPostBack)
        {

            bool Rights_Check = false;
            bool ErrFlag = false;

            ShowData();
            Load_Data_Job();
            Load_Data_Item();
            Load_Data_GST();

            if (Session["Invoice_Code"] == null)
            {
                SessionIssue_Entry_No = "";

                TransactionNoGenerate TransNO = new TransactionNoGenerate();
                string Auto_Transaction_No = TransNO.Auto_Generate_No_Numbering_Setup(SessionCcode, SessionLcode, "Invoice", SessionFinYearVal);

                txtinvoiceno.Text = Auto_Transaction_No;

                
                if (Auto_Transaction_No == "")
                {
                    ErrFlag = true;
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Auto Generate Transaction No Error... Contact Server Admin');", true);
                }
               
            }
            else
            {
                SessionIssue_Entry_No = Session["Invoice_Code"].ToString();
                txtinvoiceno.Text = SessionIssue_Entry_No;
                btnSearch_Click(sender, e);

                //txtjobno.Text = Auto_Transaction_Nos;
            }





        }
        Load_Grid_Data();
    }
    private void Load_Data_GST()
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();
            DataRow dr = null;

            SSQL = "Select * from MSTGST ";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            ddlgsttype.DataSource = DT;

            dr = DT.NewRow();
            dr["GstType"] = "-Select-";
            DT.Rows.InsertAt(dr, 0);
            ddlgsttype.DataValueField = "GstType";
            ddlgsttype.DataTextField = "GstType";
            ddlgsttype.DataBind();

        }
        catch (Exception ex)
        {

        }
    }

    private void Load_Data_Job()
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();
            DataRow dr;
            SSQL = "Select * from JobMst order by Job_No DESC ";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            ddljobno.DataSource = DT;

            dr = DT.NewRow();
            dr["Job_No"] = "-Select-";
            DT.Rows.InsertAt(dr, 0);

            ddljobno.DataValueField = "Job_No";
            ddljobno.DataTextField = "Job_No";
            ddljobno.DataBind();

        }
        catch (Exception ex)
        {

        }
    }


    private void Load_Data_Item()
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();
            DataRow dr;
            SSQL = "Select * from MstItem ";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            ddlitemname.DataSource = DT;

            dr = DT.NewRow();
            dr["Item_Name"] = "-Select-";
            dr["Item_Name"] = "-Select-";
            DT.Rows.InsertAt(dr, 0);

            ddlitemname.DataValueField = "Item_Name";
            ddlitemname.DataTextField = "Item_Name";
            ddlitemname.DataBind();

        }
        catch (Exception ex)
        {

        }
    }
    //public void Main()
    //{
    //    con.Open();
    //    SqlCommand comm = new SqlCommand("Insert into Main(Invoice_No,Invoice_Date,Due_Date,Customer_Name,Address1,Address2,Place_of_Supply,State,GST_No,PAN_No,Cargo_Type,MBL_No,MBL_Date,Shipping_Bill_No,Packages,Vessel,Shipping_Line,Shipper_Ref,Inco_Terms,Consignee,No_of_Container,Loading_Port,Discharge_Port,Container_Number)values('" + txtinvoiceno.Text + "','" + txtinvoicedate.Text + "','" + txtduedate.Text + "','" + ddlcustomername.SelectedItem.Text + "','" + txtaddress.Text + "','" + txtcity.Text + "','" + txtplace.Text + "','" + txtstate.Text + "','" + txtgstno.Text + "','" + txtpanno.Text + "','" + ddlcargotype.SelectedItem.Text + "','" + txtmblnumber.Text + "','" + txtmbldate.Text + "','" + txtshipbillno.Text + "','" + txtpackages.Text + "','" + txtvessel.Text + "','" + txtshippingline.Text + "','" + txtshipperref.Text + "','" + txtincoterms.Text + "','" + txtconsignee.Text + "','" + txtcontainer.Text + "','" + txtloadingport.Text + "','" + txtdischargeport.Text + "','" + txtcontainernumber.Text + "')", con);
    //    comm.ExecuteNonQuery();
    //    con.Close();
    //}

    //public void sub()
    //{
    //    con.Open();
    //    SqlCommand comm = new SqlCommand("Insert into Items(Invoice_No,Item_Name,HSN_Code,Currency,Amount,Exchange_Rate,Tax_Type,Non_GST_Exempt_Value,Taxable_value,GST_Type,CGST,CGST_Amount,SGST,SGST_Amount,IGST,IGST_Amount,Total_GST,Net_Amount)values('" + txtinvoiceno.Text + "','" + ddlitemname.SelectedItem.Text + "','" + txthsn.Text + "','" + ddlcurrency.SelectedItem.Text + "','" + txtamount.Text + "','" + txtexchangerate.Text + "','" + ddlgsttype.SelectedItem.Text + "','" + txtnongstvalue.Text + "','" + txttaxablevalue.Text + "','" + ddlgsttype.SelectedItem.Text + "','" + txtcgst.Text + "','" + txtcgstamt.Text + "','" + txtsgst.Text + "','" + txtsgstamt.Text + "','" + txtigst.Text + "','" + txtigstamt.Text + "','" + txttotalgst.Text + "','" + txtnetamount.Text + "')", con);
    //    comm.ExecuteNonQuery();
    //    con.Close();
    //}

    void ClearItem()
    {
        ddlitemname.SelectedItem.Text = "";
        txthsn.Text = "";
        ddlcurrency.SelectedItem.Text = "";
        txtamount.Text = "";
        txtexchangerate.Text = "";
        ddltaxtype.SelectedItem.Text = "";
        txtnongstvalue.Text = "";
        txttaxablevalue.Text = "";
        ddlgsttype.SelectedItem.Text = "";
        txtcgst.Text = "";
        txtcgstamt.Text = "";
        txtsgst.Text = "";
        txtsgstamt.Text = "";
        txtigst.Text = "";
        txtigstamt.Text = "";
        txttotalgst.Text = "";
        txtnetamount.Text = "";

    }

    void Clear()
    {
        ddljobno.SelectedItem.Text = "";
       // txtinvoiceno.Text = "";
        //txtinvoicedate.Text = "";
        txtcustomername.Text = "";
        txtaddress.Text = "";
        txtcity.Text = "";
        txtplace.Text = "";
        txtstate.Text = "";
        txtpanno.Text = "";
        txtgstno.Text = "";
        txtconsignee.Text = "";
        txtincoterms.Text = "";
        txtshippingmode.Text = "";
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
        txtshipmentscope.Text = "";
        txtduedate.Text = "";
        txtcustinvno.Text = "";

    }

    private void ShowData()
    {
        DataTable dt = new DataTable();

        dt.Columns.Add(new DataColumn("ItemName", typeof(string)));
        dt.Columns.Add(new DataColumn("HSN_Code", typeof(string)));
        dt.Columns.Add(new DataColumn("Amount", typeof(string)));
        dt.Columns.Add(new DataColumn("Currency", typeof(string)));
        dt.Columns.Add(new DataColumn("Tax_Type", typeof(string)));
        dt.Columns.Add(new DataColumn("Exchange_Rate", typeof(string)));
        dt.Columns.Add(new DataColumn("Non_GST_Exempt_Value", typeof(string)));
        dt.Columns.Add(new DataColumn("Net Amount", typeof(string)));
        dt.Columns.Add(new DataColumn("Taxable_Value", typeof(string)));
        dt.Columns.Add(new DataColumn("GST_Type", typeof(string)));
        dt.Columns.Add(new DataColumn("CGST", typeof(string)));
        dt.Columns.Add(new DataColumn("CGST_Amount", typeof(string)));
        dt.Columns.Add(new DataColumn("SGST", typeof(string)));
        dt.Columns.Add(new DataColumn("SGST_Amount", typeof(string)));
        dt.Columns.Add(new DataColumn("IGST", typeof(string)));
        dt.Columns.Add(new DataColumn("IGST_Amount", typeof(string)));
        dt.Columns.Add(new DataColumn("Total_GST", typeof(string)));
        Repeater1.DataSource = dt;
        Repeater1.DataBind();
        ViewState["Item"] = Repeater1.DataSource;
    }

    private void Load_Grid_Data()
    {
        DataTable DT = new DataTable();

        DT = (DataTable)ViewState["Item"];
        Repeater1.DataSource = DT;
        Repeater1.DataBind();
    }

    protected void ddltaxtype_SelectedIndexChanged(object sender, EventArgs e)
    {
        //string SSQL = "";
        if (ddltaxtype.SelectedItem.Text != "E")
        {

            ddlcurrency.SelectedValue = "--SELECT--";
            txtexchangerate.Text = "1.00";

        }
        else
        {
            ddlcurrency.SelectedValue = "--SELECT--";
            txtexchangerate.Text = "1.00";
        }
        //string Item_Total = txtamount.Text;
        //string Non_GST_AMT = "";
        //string Taxable_Value = "";
        //string Total_AMT = "";
        //string Ex_Val = txtexchangerate.Text;

        //if (ddltaxtype.SelectedItem.Text == "E")
        //{
        //    Non_GST_AMT = (Convert.ToDecimal(Item_Total) * Convert.ToDecimal(Ex_Val)).ToString();
        //    Taxable_Value = "0.00";
        //    txtnongstvalue.Text = Non_GST_AMT;
        //    txttaxablevalue.Text = Taxable_Value;
        //}
        //else
        //{
        //    Taxable_Value = (Convert.ToDecimal(Item_Total) * Convert.ToDecimal(Ex_Val)).ToString();
        //    Non_GST_AMT = "0.00";
        //    txttaxablevalue.Text = Taxable_Value;
        //    txtnongstvalue.Text = Non_GST_AMT;
        //}

        //TotalCalculate();
        //txtexchangerate_TextChanged(sender, e);

    }

    protected void txtexchangerate_TextChanged(object sender, EventArgs e)
    {
        decimal Item_Total = Convert.ToDecimal(txtamount.Text);
        string Non_GST_AMT = "";
        string Taxable_Value = "";
        string Total_AMT = "";
        decimal Ex_Val = Convert.ToDecimal(txtexchangerate.Text);

        if (ddltaxtype.SelectedItem.Text == "E")
        {
            Non_GST_AMT = (Convert.ToDecimal(Item_Total) * Convert.ToDecimal(Ex_Val)).ToString();
            Taxable_Value = "0.00";
            txtnongstvalue.Text = Non_GST_AMT;
            txttaxablevalue.Text = Taxable_Value;
        }
        else
        {
            Taxable_Value = (Convert.ToDecimal(Item_Total) * Convert.ToDecimal(Ex_Val)).ToString();
            Non_GST_AMT = "0.00";
            txttaxablevalue.Text = Taxable_Value;
            txtnongstvalue.Text = Non_GST_AMT;
        }
        //ddlgsttype_SelectedIndexChanged(sender, e);
    }


    public void TotalCalculate()
    {

        string Item_Total = "";
        string Non_GST_AMT = "";
        string Taxable_Value = "";
        string Total_AMT = "";
        string Ex_Val = txtexchangerate.Text;


        string CGST_Per = "0.00";
        string SGST_Per = "0.00";
        string IGST_Per = "0.00";
        string CGST_Amt = "0.00";
        string SGST_Amt = "0.00";
        string IGST_Amt = "0.00";
        string Total_GST = "0.00";
        string Final_Amount = "0.00";
        //string Non_GST_AMT = "0.00";



        Item_Total = txtamount.Text.ToString();
        Non_GST_AMT = txtnongstvalue.Text.ToString();
        Taxable_Value = txttaxablevalue.Text.ToString();
        Total_AMT = txttotal.Text.ToString();


        //if (ddltaxtype.SelectedItem.Text == "E")
        //{
        //    Non_GST_AMT = (Convert.ToDecimal(Item_Total) * Convert.ToDecimal(Ex_Val)).ToString();
        //    Taxable_Value = "0.00";
        //    txtnongstvalue.Text = Non_GST_AMT;
        //    txttaxablevalue.Text = Taxable_Value;
        //}
        //else
        //{
        //    Taxable_Value = (Convert.ToDecimal(Item_Total) * Convert.ToDecimal(Ex_Val)).ToString();
        //    Non_GST_AMT = "0.00";
        //    txttaxablevalue.Text = Taxable_Value;
        //    txtnongstvalue.Text = Non_GST_AMT;
        //}

        Total_AMT = (Convert.ToDecimal(Non_GST_AMT) + Convert.ToDecimal(Taxable_Value)).ToString();

        if (ddltaxtype.SelectedItem.Text != "E")
        {
            ddlcurrency.SelectedValue = "INR";
            Ex_Val = "1.00";
            CGST_Per = txtcgst.Text;
            SGST_Per = txtsgst.Text;
            IGST_Per = txtigst.Text;

            if (Convert.ToDecimal(Total_AMT) != 0)
            {

                //if ((Convert.ToDecimal(CGST_Per) != 0) || (Convert.ToDecimal(SGST_Per) != 0))
                //{
                //CGST Amount Calc
                CGST_Amt = (Convert.ToDecimal(Total_AMT) * Convert.ToDecimal(CGST_Per)).ToString();
                CGST_Amt = (Convert.ToDecimal(CGST_Amt) / Convert.ToDecimal(100)).ToString();
                CGST_Amt = (Math.Round(Convert.ToDecimal(CGST_Amt), 2, MidpointRounding.AwayFromZero)).ToString();

                //SGST Amount Calc
                SGST_Amt = (Convert.ToDecimal(Total_AMT) * Convert.ToDecimal(SGST_Per)).ToString();
                SGST_Amt = (Convert.ToDecimal(SGST_Amt) / Convert.ToDecimal(100)).ToString();
                SGST_Amt = (Math.Round(Convert.ToDecimal(SGST_Amt), 2, MidpointRounding.AwayFromZero)).ToString();

                Total_GST = (Convert.ToDecimal(CGST_Amt) + Convert.ToDecimal(SGST_Amt)).ToString();
                //}
                //else
                //{
                //    //IGST Amount Calc
                IGST_Amt = (Convert.ToDecimal(Total_AMT) * Convert.ToDecimal(IGST_Per)).ToString();
                IGST_Amt = (Convert.ToDecimal(IGST_Amt) / Convert.ToDecimal(100)).ToString();
                IGST_Amt = (Math.Round(Convert.ToDecimal(IGST_Amt), 2, MidpointRounding.AwayFromZero)).ToString();
                //}
            }
        }



        Total_GST = (Convert.ToDecimal(CGST_Amt) + Convert.ToDecimal(SGST_Amt) + Convert.ToDecimal(IGST_Amt)).ToString();

        Final_Amount = (Convert.ToDecimal(Total_AMT) + Convert.ToDecimal(CGST_Amt) + Convert.ToDecimal(SGST_Amt) + Convert.ToDecimal(IGST_Amt)).ToString();
        Final_Amount = (Math.Round(Convert.ToDecimal(Final_Amount), 2, MidpointRounding.AwayFromZero)).ToString();

        //CGST_Per = txtcgst.Text;
        //CGST_Amt = txtcgstamt.Text;
        //SGST_Per = txtsgst.Text;
        //SGST_Amt = txtsgstamt.Text;

        txtcgstamt.Text = CGST_Amt;
        txtsgstamt.Text = SGST_Amt;
        txtigstamt.Text = IGST_Amt;

        txttotalgst.Text = Total_GST;
        txtnetamount.Text = Final_Amount;

    }
   

    protected void btnSave_Click(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        DataTable qry_dt = new DataTable();
        bool ErrFlag = false;
        string SaveMode = "Insert";
        DataRow dr = null;
        string query = "";

        if ((ddljobno.SelectedValue == "0") || (ddljobno.SelectedValue == "-Select-"))
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Job Number...');", true);
        }
        else if (txtduedate.Text=="")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Due Date..');", true);
        }
        
        if (btnSave.Text == "Save")
        {
             
            TransactionNoGenerate TransNO = new TransactionNoGenerate();
            string Auto_Transaction_No = TransNO.Auto_Generate_No_Numbering_Setup(SessionCcode, SessionLcode, "Invoice", SessionFinYearVal);

            txtinvoiceno.Text = Auto_Transaction_No; 
            if (Auto_Transaction_No == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Auto Generate Transaction No Error... Contact Server Admin');", true);
            }

        }


       
        if (!ErrFlag)
        {
            query = "";
            //query = query + "Select * from JobMst where Job_No='" + ddljobno.SelectedItem.Text + "'";
            //qry_dt = objdata.RptEmployeeMultipleDetails(query);

            if (btnSave.Text == "Update")
            {
                query = "Delete from Main where Invoice_No='" + txtinvoiceno.Text + "' and Ccode ='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
                objdata.RptEmployeeMultipleDetails(query);
                query = "Delete from Items where Invoice_No='" + txtinvoiceno.Text + "' and Ccode ='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
                objdata.RptEmployeeMultipleDetails(query);

            }

            query = "Insert into Main(Job_No,Invoice_Date,Invoice_No,Customer_Name,Address,City,Place_of_Supply,State,GST_No,PAN_No,";
            query = query + "Consignee,Inco_Terms,Shipping_Mode,Commodity,BL_AWB_No,MBL_AWB_Date,Carrier,SB_No,SB_No_Date,Packages,";
            query = query + "Volume,Net_Weight,Gross_Weight,Vessel_Voy,No_of_Container,Container_No,Loading_Port,Destination,Shipment_Scope,Ccode,Lcode,FinYearVal,FinYearCode,Due_Date,Remarks,Cust_Inv_No)";
            query = query + "Values('" + ddljobno.SelectedItem.Text + "','" + txtinvoicedate.Text + "','" + txtinvoiceno.Text + "','" + txtcustomername.Text + "','" + txtaddress.Text + "','" + txtcity.Text + "',";
            query = query + " '" + txtplace.Text + "','" + txtstate.Text + "','" + txtgstno.Text + "','" + txtpanno.Text + "','" + txtconsignee.Text + "','" + txtincoterms.Text + "','" + txtshippingmode.Text + "',";
            query = query + "'" + txtcommodity.Text + "','" + txtblawbno.Text + "','" + txtmblawbdate.Text + "','" + txtcarrier.Text + "','" + txtsbno.Text + "','" + txtsbnodate.Text + "','" + txtpackages.Text + "',";
            query = query + "'" + txtvolume.Text + "','" + txtnetweight.Text + "','" + txtgrossweight.Text + "','" + txtvessel.Text + "','" + txtnoofcontainer.Text + "','" + txtcontainerno.Text + "',";
            query = query + "'" + txtloadingport.Text + "','" + txtdestination.Text + "','" + txtshipmentscope.Text + "','" + SessionCcode + "','" + SessionLcode + "','" + SessionFinYearVal + "','" + SessionFinYearCode + "','" + txtduedate.Text + "','"+txtremarks.Text+"','"+txtcustinvno.Text+"')";
            objdata.RptEmployeeMultipleDetails(query);

            dt = (DataTable)ViewState["Item"];
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                query = "Insert into Items(Invoice_No,Item_Name,HSN_Code,Currency,Amount,Exchange_Rate,Tax_Type,Non_GST_Exempt_Value,Taxable_value,GST_Type,";
                query = query + "CGST,CGST_Amount,SGST,SGST_Amount,IGST,IGST_Amount,Total_GST,Net_Amount,Ccode,Lcode,FinYearVal) values('" + txtinvoiceno.Text + "','" + dt.Rows[i]["ItemName"].ToString() + "',";
                query = query + "'" + dt.Rows[i]["HSN_Code"].ToString() + "','" + dt.Rows[i]["Currency"].ToString() + "','" + dt.Rows[i]["Amount"].ToString() + "','" + dt.Rows[i]["Exchange_Rate"].ToString() + "','" + dt.Rows[i]["Tax_Type"].ToString() + "','" + dt.Rows[i]["Non_GST_Exempt_Value"].ToString() + "','" + dt.Rows[i]["Taxable_Value"].ToString() + "',";
                query = query + "  '" + dt.Rows[i]["GST_Type"].ToString() + "','" + dt.Rows[i]["CGST"].ToString() + "','" + dt.Rows[i]["CGST_Amount"].ToString() + "','" + dt.Rows[i]["SGST"].ToString() + "','" + dt.Rows[i]["SGST_Amount"].ToString() + "','" + dt.Rows[i]["IGST"].ToString() + "',";
                query = query + " '" + dt.Rows[i]["IGST_Amount"].ToString() + "','" + dt.Rows[i]["Total_GST"].ToString() + "','" + dt.Rows[i]["Net Amount"].ToString() + "','" + SessionCcode + "','" + SessionLcode + "','" + SessionFinYearVal + "')";

                objdata.RptEmployeeMultipleDetails(query);

            }


            if (SaveMode == "Insert")
            {
                //Update_Trans_ID();
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Invoice Order Details Saved Successfully');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Invoice Order Details Updated Successfully');", true);
            }
            if (btnSave.Text == "Save")
            {
                TransactionNoGenerate TransNO = new TransactionNoGenerate();
                Auto_Transaction_No = TransNO.Auto_Generate_No_Numbering_Setup_Update(SessionCcode, SessionLcode, "Invoice", SessionFinYearVal);
                if (Auto_Transaction_No == "")
                {
                    ErrFlag = true;
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Auto Generate Transaction No Error... Contact Server Admin');", true);
                }
                else
                {
                    txtinvoiceno.Text = Auto_Transaction_No;
                }
            }
            Session["Invoice_Code"] = txtinvoiceno.Text;
            btnSave.Text = "Update";
            Response.Redirect("InvoiceMain.aspx");
        }
        
    }

    protected void ddlgsttype_SelectedIndexChanged(object sender, EventArgs e)
    {


        string SSQL = "";
        DataTable DT = new DataTable();

        SSQL = "Select * from MstGst where GSTType='" + ddlgsttype.SelectedValue + "'";
        DT = objdata.RptEmployeeMultipleDetails(SSQL);
        if (DT.Rows.Count != 0)
        {
            txtcgst.Text = DT.Rows[0]["CGST"].ToString();
            txtsgst.Text = DT.Rows[0]["SGST"].ToString();
            txtigst.Text = DT.Rows[0]["IGST"].ToString();
        }


        TotalCalculate();
    }

    protected void GridEditClick(object sender,CommandEventArgs e)
    {
        LinkButton button = (sender as LinkButton);
        RepeaterItem item = button.NamingContainer as RepeaterItem;
        int index = item.ItemIndex;
        Edit(sender, index);

        ((LinkButton)Repeater1.Items[index].FindControl("btnEditGrid")).Focus();
    }


    private void Edit(object sender, int Row_No)
    {
        try
        {
            
            int i = Row_No;

            DataTable dt = new DataTable();
            dt = (DataTable)ViewState["Item"];

            

            Label lblitemname = Repeater1.Items[i].FindControl("lblitemname") as Label;
            Label lblhsn = Repeater1.Items[i].FindControl("lblhsn") as Label;
            Label lblamount = Repeater1.Items[i].FindControl("lblamount") as Label;
            Label lblcurrency = Repeater1.Items[i].FindControl("lblcurrency") as Label;


            Label lblexchangerate = Repeater1.Items[i].FindControl("lblexchangerate") as Label;
            Label lbltaxtype = Repeater1.Items[i].FindControl("lbltaxtype") as Label;
            Label lblnongst = Repeater1.Items[i].FindControl("lblnongst") as Label;
            Label lbltaxvalue = Repeater1.Items[i].FindControl("lbltaxvalue") as Label;
            Label lblgsttype = Repeater1.Items[i].FindControl("lblgsttype") as Label;

            Label lblcgst = Repeater1.Items[i].FindControl("lblcgst") as Label;
            Label lblcgstamt = Repeater1.Items[i].FindControl("lblcgstamt") as Label;
            Label lblsgst = Repeater1.Items[i].FindControl("lblsgst") as Label;
            Label lblsgstamt = Repeater1.Items[i].FindControl("lblsgstamt") as Label;
            Label lbligst = Repeater1.Items[i].FindControl("lbligst") as Label;

            Label lbligstamt = Repeater1.Items[i].FindControl("lbligstamt") as Label;
            Label lbltotgst = Repeater1.Items[i].FindControl("lbltotgst") as Label;
            Label lblnetamt = Repeater1.Items[i].FindControl("lblnetamt") as Label;

            ddlitemname.SelectedItem.Text = lblitemname.Text;
            txthsn.Text = lblhsn.Text;
            ddltaxtype.SelectedItem.Text = lbltaxtype.Text;
            ddlcurrency.SelectedItem.Text = lblcurrency.Text;
            txtexchangerate.Text = lblexchangerate.Text;
            txtamount.Text = lblamount.Text;
            txtnongstvalue.Text = lblnongst.Text;
            txttaxablevalue.Text = lbltaxvalue.Text;
            ddlgsttype.SelectedItem.Text = lblgsttype.Text;
            txtcgst.Text = lblcgst.Text;
            txtcgstamt.Text = lblcgstamt.Text;
            txtsgst.Text = lblsgst.Text;
            txtsgstamt.Text = lblsgstamt.Text;
            txtigst.Text = lbligst.Text;
            txtigstamt.Text = lbligstamt.Text;
            txttotalgst.Text = lbltotgst.Text;
            txtnetamount.Text = lblnetamt.Text;

            dt.Rows.RemoveAt(i);
            dt.AcceptChanges();

            Load_Grid_Data();   

        }
        catch (Exception ex)
        {

        }

    }

    protected void btnadd_Click(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        bool ErrFlag = false;
        DataRow dr = null;
        dt = (DataTable)ViewState["Item"];

        string SSQL = "";
        DataTable DT = new DataTable();


        if (ddljobno.SelectedItem.Text == "" || ddljobno.SelectedItem.Text == "-Select-")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "SaveMsgAlert('Select the Job No...');", true);
        }


        if (!ErrFlag)
        {
            dr = dt.NewRow();

            dr["ItemName"] = ddlitemname.SelectedItem.Text;
            dr["HSN_Code"] = txthsn.Text;
            dr["Amount"] = txtamount.Text;
            dr["Currency"] = ddlcurrency.SelectedValue;
            dr["Exchange_Rate"] = txtexchangerate.Text;
            dr["Tax_Type"] = ddltaxtype.SelectedValue;
            dr["Non_GST_Exempt_Value"] = txtnongstvalue.Text;
            dr["Taxable_Value"] = txttaxablevalue.Text;
            dr["GST_Type"] = ddlgsttype.SelectedItem.Text;

            dr["CGST"] = txtcgst.Text;
            dr["CGST_Amount"] = txtcgstamt.Text;
            dr["SGST"] = txtsgst.Text;
            dr["SGST_Amount"] = txtsgstamt.Text;
            dr["IGST"] = txtigst.Text;
            dr["IGST_Amount"] = txtigstamt.Text;
            dr["Total_GST"] = txttotalgst.Text;
            dr["Net Amount"] = txtnetamount.Text;


            dt.Rows.Add(dr);
            ViewState["Item"] = dt;
            Repeater1.DataSource = dt;
            Repeater1.DataBind();

            //if (btnadd.Text == "Add")
            //{
            //    SSQL = "Select * from Item_Sub where Item_Name='" + ddlitemname.SelectedItem.Text + "' and Invoice_No='" + txtinvoiceno.Text + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
            //}

            ////if (btnadd.Text == "Update")
            ////{
            ////    SSQL = "Select * from Item_Sub where Item_Name='" + ItemName + "' and Invoice_No='" + txtinvoiceno.Text + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
            ////}
            //DT = objdata.RptEmployeeMultipleDetails(SSQL);
            //if (DT.Rows.Count != 0)
            //{
            //    SSQL = "Delete from Item_Sub where Item_Name='" + ddlitemname.SelectedItem.Text + "' and Invoice_No='" + txtinvoiceno.Text + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
            //    objdata.RptEmployeeMultipleDetails(SSQL);
            //}



            //SSQL = "Insert into Item_Sub(Invoice_No,Item_Name,HSN_Code,Currency,Amount,Exchange_Rate,Tax_Type,Non_GST_Exempt_Value,Taxable_value,GST_Type,";
            //SSQL = SSQL + "CGST,CGST_Amount,SGST,SGST_Amount,IGST,IGST_Amount,Total_GST,Net_Amount,Ccode,Lcode,FinYearVal) values('" + txtinvoiceno.Text + "','" + ddlitemname.SelectedItem.Text + "','" + txthsn.Text + "',";
            //SSQL = SSQL + "'" + ddlcurrency.SelectedValue + "','" + txtamount.Text + "','" + txtexchangerate.Text + "','" + ddltaxtype.SelectedValue + "','" + txtnongstvalue.Text + "',";
            //SSQL = SSQL + "'" + txttaxablevalue.Text + "','" + ddlgsttype.SelectedItem.Text + "','" + txtcgst.Text + "','" + txtcgstamt.Text + "','" + txtsgst.Text + "','" + txtsgstamt.Text + "',";
            //SSQL = SSQL + "'" + txtigst.Text + "','" + txtigstamt.Text + "','" + txttotalgst.Text + "','" + txtnetamount.Text + "','" + SessionCcode + "','" + SessionLcode + "','" + SessionFinYearVal + "')";
            //DT = objdata.RptEmployeeMultipleDetails(SSQL);

            ddlitemname.SelectedIndex = 0;
            txthsn.Text = "";
            txtamount.Text = "1.00";
            txtnetamount.Text = "";
            txtnongstvalue.Text = "";
            txtexchangerate.Text = "1.00";
            ddltaxtype.SelectedIndex = 0;
            ddlgsttype.SelectedIndex = 0;
            txtcgst.Text = "";
            txtsgst.Text = "";
            txttaxablevalue.Text = "";
            txtcgstamt.Text = "";
            txtsgstamt.Text = "";
            txttotalgst.Text = "";
            txtigst.Text = "";
            txtigstamt.Text = "";


            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Item Details Added Successfully');", true);

        }
        //ClearItem();
        btnadd.Text = "Add";
    }

    protected void GridDeleteClick(object sender, CommandEventArgs e)
    {
        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["Item"];
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            if (dt.Rows[i]["ItemName"].ToString() == e.CommandName.ToString())
            {
                dt.Rows.RemoveAt(i);
                dt.AcceptChanges();
            }
        }
        ViewState["Item"] = dt;
        Load_Grid_Data();
    }

    //private void Delete()
    //{
    //    DataTable dt = new DataTable();
    //    dt = (DataTable)ViewState["Item"];
    //    for (int i = 0; i < dt.Rows.Count; i++)
    //    {
    //        if (Convert.ToDecimal(i) )
    //        {
    //            dt.Rows.RemoveAt(i);
    //            dt.AcceptChanges();
    //        }
    //    }
    //    ViewState["Item"] = dt;
    //    Load_Grid_Data();
    //}

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Clear();
        ClearItem();
        Response.Redirect("InvoiceMain.aspx");
    }

    protected void ddlitemname_SelectedIndexChanged(object sender, EventArgs e)
    {
        string query = "";


        DataTable dt = new DataTable();

        query = "Select HSN_Code from MstItem where Item_Name='" + ddlitemname.SelectedValue + "'";
        dt = objdata.RptEmployeeMultipleDetails(query);

        if (dt.Rows.Count > 0)
        {
            txthsn.Text = dt.Rows[0]["HSN_Code"].ToString();
            //txtamount.Text = dt.Rows[0]["Amount"].ToString();
        }
    }
    protected void ddljobno_SelectedIndexChanged(object sender, EventArgs e)
    {
        string SSQL = "";
        DataTable DT = new DataTable();

        SSQL = "Select * from JobMst where Job_No='" + ddljobno.SelectedItem.Text + "'";

        DT = objdata.RptEmployeeMultipleDetails(SSQL);



        txtcustomername.Text = DT.Rows[0]["Customer_Name"].ToString();
        txtaddress.Text = DT.Rows[0]["Address"].ToString();
        txtcity.Text = DT.Rows[0]["City"].ToString();
        txtplace.Text = DT.Rows[0]["Place_of_Supply"].ToString();
        txtstate.Text = DT.Rows[0]["State"].ToString();
        txtgstno.Text = DT.Rows[0]["GST_No"].ToString();
        txtpanno.Text = DT.Rows[0]["PAN_No"].ToString();
        txtconsignee.Text = DT.Rows[0]["Consignee"].ToString();
        txtincoterms.Text = DT.Rows[0]["Inco_Terms"].ToString();
        txtshippingmode.Text = DT.Rows[0]["Shipping_Mode"].ToString();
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
        txtshipmentscope.Text = DT.Rows[0]["Shipment_Scope"].ToString();
        //txtremarks.Text = DT.Rows[0]["Remarks"].ToString();
        txtcustinvno.Text = DT.Rows[0]["Cust_Inv_No"].ToString();
    }

    //protected void btnApproval_Click(object sender, EventArgs e)
    //{
    //    string query = "";
    //    //User Rights Check Start
    //    bool ErrFlag = false;
    //    bool Rights_Check = false;

    //    DataTable DT = new DataTable();
    //    query = "Select * from Main where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' And FinYearCode='" + SessionFinYearCode + "' And Job_No='" + ddljobno.SelectedItem.Text + "' And SO_Status = '1'";
    //    DT = objdata.RptEmployeeMultipleDetails(query);
    //    if (DT.Rows.Count != 0)
    //    {
    //        ErrFlag = true;
    //        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Invoice Details Already Approved..');", true);
    //    }
    //    if (!ErrFlag)
    //    {
    //        DataTable dt = new DataTable();
    //        query = "Select * from Main where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' And FinYearCode='" + SessionFinYearCode + "' And Job_No='" + ddljobno.SelectedItem.Text + "'";
    //        dt = objdata.RptEmployeeMultipleDetails(query);
    //        if (dt.Rows.Count > 0)
    //        {
    //            query = "update Main set SO_Status='1' where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' And FinYearCode='" + SessionFinYearCode + "' And Job_No='" + ddljobno.SelectedItem.Text + "'";
    //            objdata.RptEmployeeMultipleDetails(query);

    //        }
    //        Response.Redirect("InvoiceMain.aspx");

    //    }
    //}

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        //Search Sales_Order
        string query = "";
        DataTable DT = new DataTable();
        query = "Select * from Main where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' And FinYearCode='" + SessionFinYearCode + "' And Invoice_No='" + txtinvoiceno.Text + "'";


        DT = objdata.RptEmployeeMultipleDetails(query);

        ddljobno.SelectedValue = DT.Rows[0]["Job_No"].ToString();
        txtduedate.Text = DT.Rows[0]["Due_Date"].ToString();
        txtcustomername.Text = DT.Rows[0]["Customer_Name"].ToString();
        txtaddress.Text = DT.Rows[0]["Address"].ToString();
        txtcity.Text = DT.Rows[0]["City"].ToString();
        txtplace.Text = DT.Rows[0]["Place_of_Supply"].ToString();
        txtstate.Text = DT.Rows[0]["State"].ToString();
        txtgstno.Text = DT.Rows[0]["GST_No"].ToString();
        txtpanno.Text = DT.Rows[0]["PAN_No"].ToString();
        txtconsignee.Text = DT.Rows[0]["Consignee"].ToString();
        txtincoterms.Text = DT.Rows[0]["Inco_Terms"].ToString();
        txtshippingmode.Text = DT.Rows[0]["Shipping_Mode"].ToString();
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
        txtshipmentscope.Text = DT.Rows[0]["Shipment_Scope"].ToString();
        txtremarks.Text = DT.Rows[0]["Remarks"].ToString();
        txtcustinvno.Text = DT.Rows[0]["Cust_Inv_No"].ToString();

        DataTable dt = new DataTable();
        query = "Select Item_Name[ItemName],Net_Amount[Net Amount],* from Items where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' And Invoice_No='" + txtinvoiceno.Text + "'";
        dt = objdata.RptEmployeeMultipleDetails(query);
        ViewState["Item"] = dt;
        Repeater1.DataSource = dt;
        Repeater1.DataBind();

        btnSave.Text = "Update";
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        Clear();
        ClearItem();
    }
}


