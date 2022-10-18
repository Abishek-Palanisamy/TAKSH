<%@ Page Language="C#" MasterPageFile="~/MainPage.master" AutoEventWireup="true" CodeFile="RptInventry.aspx.cs" Inherits="Reports_RptInventry" Title="" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script type="text/javascript">
    //On UpdatePanel Refresh
    var prm = Sys.WebForms.PageRequestManager.getInstance();
    if (prm != null) {
        prm.add_endRequest(function(sender, e) {
            if (sender._postBackSettings.panelsToUpdate != null) {
                $('.date-picker').datepicker({ format: 'dd/mm/yyyy' });
                $('.js-states').select2();
            }
        });
    };
</script>

<div class="page-breadcrumb">
   <ol class="breadcrumb container">
     <h4><li class="active">Invoice Report</li></h4> 
   </ol>
</div>

               
<div id="main-wrapper" class="container">
 <div class="row">
    <div class="col-md-12">
        <div class="col-md-9">
			<div class="panel panel-white">
			<div class="panel panel-primary">
				<div class="panel-heading clearfix">
					<h4 class="panel-title">Invoice Report</h4>
				</div>
			</div>
				<form class="form-horizontal">
				
				<div class="panel-body">
				  
				   <div class="col-md-12">
					<div class="row">
                        <div class="form-group col-md-4">
                             
                        </div>
                    </div>
                    <div class="row">
                        <div class="form-group col-md-4">
                            <label for="exampleInputName">Invoice No</label>
                            <asp:DropDownList ID="txtinvoiceno" runat="server" class="js-states form-control" AutoPostBack="true">
                            </asp:DropDownList>
                        </div>
                        <div class="form-group col-md-8">
                            <br />

                            <asp:Button ID="btnReport" class="btn btn-success" runat="server"
                                Text="Report" OnClick="btnReport_Click" Width="170px" />
                            <asp:Button ID="btnCancel" class="btn btn-danger" runat="server" Text="Cancel"
                                OnClick="btnCancel_Click" />

                        </div>
                        </div>
                       <div class="row">
                        <div class="form-group col-md-4">
                            <label for="exampleInputName">Invoice No</label>
                            <asp:DropDownList ID="txttaxinvoice" runat="server" class="js-states form-control" AutoPostBack="true">
                            </asp:DropDownList>
                        </div>
                        <div class="form-group col-md-8">
                            <br />

                            <asp:Button ID="btnTaxInvoice" class="btn btn-success" runat="server" Text="TaxInvoice"
                                OnClick="btnTaxInvoice_Click" Width="170px" />
                            <asp:Button ID="btncance" class="btn btn-danger" runat="server" Text="Cancel"  OnClick="btncance_Click" />
                        </div>
                        </div>
                       <div class="row">
                        <div class="form-group col-md-4">
                            <label for="exampleInputName">Invoice No</label>
                            <asp:DropDownList ID="txtbos" runat="server" class="js-states form-control" AutoPostBack="true">
                            </asp:DropDownList>
                        </div>
                        <div class="form-group col-md-8">
                            <br />

                            <asp:Button ID="btnbos" class="btn btn-success" runat="server" Text="Bill of Supply"
                                OnClick="btnbos_Click" Width="170px" />
                            <asp:Button ID="btncanc" class="btn btn-danger" runat="server" Text="Cancel"  OnClick="btncanc_Click"/>
                        </div>
                    </div>
				     </div>
			       </div>
	
				   <div class="form-group row"></div>
                   <div class="form-group row"></div>
                    
					<!-- Button start -->   
		                 <div class="txtcenter">
                             
                        </div> 
                    <!-- Button end -->					
				</div><!-- panel body end -->
				</form>
			</div><!-- panel white end -->
			</div><!-- col-9 end -->
		    <!-- Dashboard start -->
		        
		    <!-- Dashboard End -->
		    <div class="col-md-2"></div>
		    <div class="col-md-2"></div>
            
      
     
  </div> <!-- col 12 end -->
 </div><!-- row end -->
  </div><!-- main-wrapper end -->
</asp:Content>

