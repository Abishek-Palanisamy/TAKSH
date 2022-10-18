<%@ Page Title="" Language="C#" MasterPageFile="~/MainPage.master" AutoEventWireup="true" CodeFile="Consignee.aspx.cs" Inherits="master_forms_Consignee" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script src='<%= ResolveUrl("../assets/js/master_list_jquery.min.js") %>'></script>
<script src='<%= ResolveUrl("../assets/js/master_list_jquery-ui.min.js") %>'></script>
<link href="<%= ResolveUrl("../assets/css/master_list_jquery-ui.css") %>" rel="stylesheet" type="text/css"/>

    <style>
.add-on .input-group-btn > .btn {
    border-left-width: 0;
    left:-2px;
    -webkit-box-shadow: inset 0 1px 1px rgba(0, 0, 0, 0.075);
            box-shadow: inset 0 1px 1px rgba(0, 0, 0, 0.075);
}
/* stop the glowing blue shadow */
.add-on .form-control:focus {
    -webkit-box-shadow: none; 
            box-shadow: none;
    border-color:#cccccc; 
}
</style>
<script type="text/javascript">
    //On UpdatePanel Refresh
    var prm = Sys.WebForms.PageRequestManager.getInstance();
    if (prm != null) {
        prm.add_endRequest(function (sender, e) {
            if (sender._postBackSettings.panelsToUpdate != null) {
                $('#example').dataTable();
                $('.js-states').select2();
            }
        });
    };
</script>

<script type="text/javascript">
    function SaveMsgAlert(msg) {
        swal(msg);
    }
</script>
   <div class="page-breadcrumb">
                    <ol class="breadcrumb container">
                   <h4> 
                    </ol>
                </div>
    <div id="main-wrapper" class="container">
        <div class="row">
            <div class="col-md-12">
                <div class="col-md-9">
                    <div class="panel panel-white">
                        <div class="panel panel-primary">
                            <div class="panel-heading clearfix">
                                <h4 class="panel-title">Consignee</h4>
                            </div>
                        </div>
                        <form class="form-horizontal">
                            <div class="panel-body">
                                <div class="col-md-12">
                                    <div class="row">
                                        <div class="form-group col-md-4">
                                            <label for="exampleInputName">Consignee<span class="mandatory">*</span></label>
                                            <asp:TextBox ID="txtconsignee" class="form-control" runat="server"></asp:TextBox>
                                            <asp:RequiredFieldValidator ControlToValidate="txtconsignee" ValidationGroup="Validate_Field" class="form_error" ID="validate1" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                            </asp:RequiredFieldValidator>
                                        </div>
                                        <div class="form-group col-md-4">
                                            <label for="exampleInputName">Tel No.</label>
                                            <div class="form-group row">
                                                <div class="col-sm-4">
                                                    <asp:TextBox ID="txtStdCode" MaxLength="5" class="form-control" runat="server"></asp:TextBox>
                                                   <%-- <cc1:filteredtextboxextender id="FilteredTextBoxExtender5" runat="server" filtermode="ValidChars" filtertype="Custom,Numbers"
                                                        targetcontrolid="txtStdCode" validchars="0123456789">
                                                    </cc1:filteredtextboxextender>--%>
                                                </div>
                                                <div class="col-sm-8">
                                                    <asp:TextBox ID="txttelno" MaxLength="7" class="form-control" runat="server"></asp:TextBox>
                                                    <asp:RegularExpressionValidator ID="RegExpValdTelNo" ValidationExpression="[0-9]{7}" runat="server" class="form_error"
                                                        ControlToValidate="txttelno" ValidationGroup="Validate_Field" ErrorMessage="Tel.No length 7">
                                                    </asp:RegularExpressionValidator>
                                                   <%-- <cc1:filteredtextboxextender id="FilteredTextBoxExtender1" runat="server" filtermode="ValidChars" filtertype="Custom,Numbers"
                                                        targetcontrolid="txtTel_no" validchars="0123456789">
                                                    </cc1:filteredtextboxextender>--%>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="form-group col-md-4">
                                    <label for="exampleInputName">Mobile No <span class="mandatory">*</span></label>
                                    <div class="form-group row">
                                        <div class="col-sm-4">
                                            <asp:TextBox ID="txtmblCode" Text="+91" class="form-control" runat="server" ReadOnly="true"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-8">
                                            <asp:TextBox ID="txtmobileno" MaxLength="10" class="form-control" runat="server"></asp:TextBox>
                                            <asp:RequiredFieldValidator ControlToValidate="txtmobileno" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator5" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                            </asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" ValidationExpression="[0-9]{10}" runat="server" class="form_error"
                                                ControlToValidate="txtmobileno" ValidationGroup="Validate_Field" ErrorMessage="Mobile.No length 10">
                                            </asp:RegularExpressionValidator>
                                            <%--<cc1:filteredtextboxextender id="FilteredTextBoxExtender2" runat="server" filtermode="ValidChars" filtertype="Custom,Numbers"
                                                targetcontrolid="txtMobile_no" validchars="0123456789">
                                            </cc1:filteredtextboxextender>--%>
                                        </div>
                                    </div>
                                </div>
                                    </div>
                                </div>
                                <div class="col-md-12">
                                    <div class="row">
                                         <div class="form-group col-md-6">
                                            <label for="exampleInputName">Address <span class="mandatory">*</span></label>
                                            <asp:TextBox ID="txtaddress" class="form-control" runat="server"></asp:TextBox>
                                             <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ErrorMessage="RegularExpressionValidator" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ControlToValidate="txtmailid"></asp:RegularExpressionValidator>
                                        </div>
                                        <div class="form-group col-md-6">
                                            <label for="exampleInputName">Mail ID<span class="mandatory">*</span></label>
                                            <asp:TextBox ID="txtmailid" class="form-control" runat="server"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            <!-- Button start -->
                            <div class="col-md-12">
                                <div class="row">
                                    <div class="txtcenter">
                                        <div class="col-sm-11">
                                            <asp:Button ID="btnSave" class="btn btn-success" runat="server" Text="Save" OnClick="btnSave_Click" />
                                            <%--<asp:Button ID="Button1" class="btn btn-primary" data-toggle="modal" data-target=".bs-example-modal-lg" runat="server" Text="View" />--%>
                                            <asp:Button ID="btnCancel" class="btn btn-danger" runat="server" Text="Cancel" OnClick="btnCancel_Click"/>
                                             <asp:Button ID="btnClear" class="btn btn-success" runat="server" Text="Clear"  OnClick="btnClear_Click"/>
                                        </div>
                                    </div>
                                </div>
                            </div>
                                <div class="col-md-12">
					    <div class="row">					            
					      <asp:Repeater ID="Repeater1" runat="server" EnableViewState="false">
					            <HeaderTemplate>
                                    <table id="example" class="display table">
                                        <thead>
                                            <tr>
                                                <th>Cargo Type</th>
                                                <th>MBL Number</th>
                                                <th>MBL Date</th>
                                                <th>Shipping Ref</th>
                                                <th>Mode</th>
                                            </tr>
                                        </thead>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <tr>
                                        <td><%# Eval("Cargo_Type")%></td>
                                        <td><%# Eval("MBL_No")%></td>
                                        <td><%# Eval("MBL_Date")%></td>
                                        <td><%# Eval("Shipping_Ref")%></td>
                                        
                                        <td>
                                            <asp:LinkButton ID="btnEditGrid" class="btn btn-success btn-sm fa fa-pencil"  runat="server" 
                                                Text="" OnCommand="GridEditClick" CommandArgument="Edit" CommandName='<%# Eval("GstType")%>'>
                                            </asp:LinkButton>
                                            <asp:LinkButton ID="btnDeleteGrid" class="btn btn-danger btn-sm fa fa-trash-o"  runat="server"
                                                Text="" OnCommand="GridDeleteClick" CommandArgument="Delete" CommandName='<%# Eval("GstType")%>' 
                                                CausesValidation="true" OnClientClick="return confirm('Are you sure you want to delete this Consignee details?');">
                                            </asp:LinkButton>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                                <FooterTemplate></table></FooterTemplate>                                
					        </asp:Repeater>
					    </div>
					</div>
                         </div>
                    </div>
                </div>
                <!-- Dashboard start -->
                <div class="col-lg-3 col-md-6">
                    <div class="panel panel-white" style="height: 100%;">
                        <div class="panel-heading">
                            <h4 class="panel-title">Dashboard Details</h4>
                            <div class="panel-control">
                            </div>
                        </div>
                        <div class="panel-body">
                        </div>
                    </div>
                </div>

                <div class="col-lg-3 col-md-6">
                    <div class="panel panel-white">
                        <div class="panel-body">
                            <div class="live-tile flip ha" data-mode="flip" data-speed="750" data-delay="3000">
                            </div>
                        </div>
                    </div>
                    <div class="panel panel-white">
                        <div class="panel-body">
                            <div class="live-tile flip ha" data-mode="flip" data-speed="750" data-delay="3000">
                            </div>
                        </div>
                    </div>

                </div>
                <!-- Dashboard End -->
            </div>
        </div>
    </div>
</asp:Content>

