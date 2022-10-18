<%@ Page Title="" Language="C#" MasterPageFile="~/MainPage.master" AutoEventWireup="true" CodeFile="InvoiceSub.aspx.cs" Inherits="InvoiceSub" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script src='<%= ResolveUrl("../assets/js/master_list_jquery.min.js") %>'></script>
    <script src='<%= ResolveUrl("../assets/js/master_list_jquery-ui.min.js") %>'></script>
    <%--<link href="<%= ResolveUrl("../assets/css/master_list_jquery-ui.css") %>" rel="stylesheet" type="text/css" />--%>

    <script type="text/javascript">
        //On UpdatePanel Refresh
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm != null) {
            prm.add_endRequest(function (sender, e) {
                if (sender._postBackSettings.panelsToUpdate != null) {
                    $('#TblWeightList').dataTable();
                    $('.date-picker').datepicker({ autoclose: true, format: 'dd/mm/yyyy' });
                    $('.select2').select2();
                }
            });
        };
    </script>
    <script type="text/javascript">
        //On UpdatePanel Refresh
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm != null) {
            prm.add_endRequest(function (sender, e) {
                if (sender._postBackSettings.panelsToUpdate != null) {
                    $('.date-picker').datepicker({ format: 'dd/mm/yyyy' });
                    $('.select2').select2();
                    $('#TblWeightList').dataTable();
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
                <li class="active">Invoice Entry</li>
            </h4>
        </ol>
    </div>
    <div id="main-wrapper" class="container">
        <div class="row">
            <div class="col-md-12">
                <div class="col-md-12">
                    <div class="panel panel-white">
                        <div></div>
                        <div class="panel panel-primary">
                            <div class="panel-heading clearfix">
                                <h4 class="panel-title">Invoice Entry</h4>
                            </div>
                        </div>
                        <form class="form-horizontal">
                            <div class="panel-body">
                                <div class="col-md-12">
                                    <div class="row">
                                        <div class="form-group col-md-3">
                                            <label for="exampleInputName">Job No <span class="mandatory">*</span></label>
                                            <asp:DropDownList ID="ddljobno" runat="server" AutoPostBack="true" class="form-control" OnSelectedIndexChanged="ddljobno_SelectedIndexChanged"></asp:DropDownList>
                                        </div>
                                        <%--<asp:LinkButton ID="btnSearch" class="btn btn-primary btn-addon  btn-rounded btn-sm" runat="server" OnClick="btnSearch_Click"><i class="fa fa-search"></i>Search</asp:LinkButton>--%>
                                        <div class="form-group col-md-3">
                                            <label for="exampleInputName">Invoice Date<span class="mandatory">*</span></label>
                                            <asp:TextBox ID="txtinvoicedate" class="form-control date-picker" runat="server" AutoComplete="off"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-md-3">
                                            <label for="exampleInputName">Due Date<span class="mandatory">*</span></label>
                                            <asp:TextBox ID="txtduedate" class="form-control date-picker" runat="server" AutoComplete="off"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-md-3">
                                            <label for="exampleInputName">Invoice No<span class="mandatory">*</span></label>
                                            <asp:Label ID="txtinvoiceno" class="form-control" runat="server"></asp:Label>
                                        </div>
                                        <div class="form-group col-md-3">
                                            <label for="exampleInputName">Customer Name <span class="mandatory">*</span></label>
                                            <asp:Label ID="txtcustomername" runat="server" class="form-control"></asp:Label>
                                        </div>
                                        <div class="form-group col-md-3">
                                            <label for="exampleInputName">Address <span class="mandatory">*</span></label>
                                            <asp:TextBox ID="txtaddress" class="form-control" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-md-3">
                                            <label for="exampleInputName">City<span class="mandatory">*</span></label>
                                            <asp:Label ID="txtcity" class="form-control" runat="server"></asp:Label>
                                        </div>
                                        <div class="form-group col-md-3">
                                            <label for="exampleInputName">Place of Supply<span class="mandatory">*</span></label>
                                            <asp:Label ID="txtplace" class="form-control" runat="server"></asp:Label>
                                        </div>
                                        <div class="form-group col-md-3">
                                            <label for="exampleInputName">State<span class="mandatory">*</span></label>
                                            <asp:Label ID="txtstate" class="form-control" runat="server"></asp:Label>
                                        </div>
                                        <div class="form-group col-md-3">
                                            <label for="exampleInputName">GST No<span class="mandatory">*</span></label>
                                            <asp:Label ID="txtgstno" class="form-control" runat="server"></asp:Label>
                                        </div>
                                        <div class="form-group col-md-3">
                                            <label for="exampleInputName">PAN No<span class="mandatory">*</span></label>
                                            <asp:Label ID="txtpanno" class="form-control" runat="server"></asp:Label>
                                        </div>
                                        <div class="form-group col-md-3">
                                            <label for="exampleInputName">Customer Invoice No<span class="mandatory">*</span></label>
                                            <asp:Label ID="txtcustinvno" class="form-control" runat="server"></asp:Label>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-12">
                                    <div class="row">
                                        <div class="form-group col-md-3">
                                            <label for="exampleInputName">Consignee  <span class="mandatory">*</span></label>
                                            <asp:Label ID="txtconsignee" runat="server" class="form-control"></asp:Label>
                                        </div>
                                        <div class="form-group col-md-3">
                                            <label for="exampleInputName">Inco Terms<span class="mandatory">*</span></label>
                                            <asp:Label ID="txtincoterms" runat="server" class="form-control"></asp:Label>
                                        </div>
                                        <div class="form-group col-md-3">
                                            <label for="exampleInputName">Shipping Mode<span class="mandatory">*</span></label>
                                            <asp:Label ID="txtshippingmode" runat="server" class="form-control"></asp:Label>
                                        </div>

                                        <div class="form-group col-md-3">
                                            <label for="exampleInputName">Commodity<span class="mandatory">*</span></label>
                                            <asp:Label ID="txtcommodity" runat="server" class="form-control"></asp:Label>
                                        </div>
                                        <div class="form-group col-md-3">
                                            <label for="exampleInputName">BL/AWB NO<span class="mandatory">*</span></label>
                                            <asp:Label ID="txtblawbno" class="form-control" runat="server"></asp:Label>
                                        </div>
                                        <div class="form-group col-md-3">
                                            <label for="exampleInputName">MBL/AWB Date<span class="mandatory">*</span></label>
                                            <asp:Label ID="txtmblawbdate" class="form-control date-picker" runat="server"></asp:Label>
                                        </div>
                                        <div class="form-group col-md-3">
                                            <label for="exampleInputName">Carrier<span class="mandatory">*</span></label>
                                            <asp:Label ID="txtcarrier" runat="server" class="form-control"></asp:Label>
                                        </div>
                                        <div class="form-group col-md-3">
                                            <label for="exampleInputName">SB NO<span class="mandatory">*</span></label>
                                            <asp:Label ID="txtsbno" class="form-control" runat="server"></asp:Label>
                                        </div>
                                        <div class="form-group col-md-3">
                                            <label for="exampleInputName">SB No Date<span class="mandatory">*</span></label>
                                            <asp:Label ID="txtsbnodate" class="form-control" runat="server"></asp:Label>
                                        </div>
                                        <div class="form-group col-md-3">
                                            <label for="exampleInputName">Packages<span class="mandatory">*</span></label>
                                            <asp:Label ID="txtpackages" class="form-control" runat="server"></asp:Label>
                                        </div>
                                        <div class="form-group col-md-3">
                                            <label for="exampleInputName">Volume<span class="mandatory">*</span></label>
                                            <asp:Label ID="txtvolume" class="form-control" runat="server"></asp:Label>
                                        </div>
                                        <div class="form-group col-md-3">
                                            <label for="exampleInputName">Net Weight<span class="mandatory">*</span></label>
                                            <asp:Label ID="txtnetweight" class="form-control" runat="server"></asp:Label>
                                        </div>

                                        <div class="form-group col-md-3">
                                            <label for="exampleInputName">Gross Weight<span class="mandatory">*</span></label>
                                            <asp:Label ID="txtgrossweight" class="form-control" runat="server"></asp:Label>
                                        </div>
                                        <div class="form-group col-md-3">
                                            <label for="exampleInputName">Vessel/Voy<span class="mandatory">*</span></label>
                                            <asp:Label ID="txtvessel" class="form-control" runat="server"></asp:Label>
                                        </div>
                                        <div class="form-group col-md-3">
                                            <label for="exampleInputName">No of Container<span class="mandatory">*</span></label>
                                            <asp:Label ID="txtnoofcontainer" class="form-control" runat="server"></asp:Label>
                                        </div>
                                        <div class="form-group col-md-3">
                                            <label for="exampleInputName">Container No<span class="mandatory">*</span></label>
                                            <asp:Label ID="txtcontainerno" class="form-control" runat="server"></asp:Label>
                                        </div>
                                        <div class="form-group col-md-3">
                                            <label for="exampleInputName">Loading Port<span class="mandatory">*</span></label>
                                            <asp:Label ID="txtloadingport" class="form-control" runat="server"></asp:Label>
                                        </div>
                                        <div class="form-group col-md-3">
                                            <label for="exampleInputName">Destination<span class="mandatory">*</span></label>
                                            <asp:Label ID="txtdestination" class="form-control" runat="server"></asp:Label>
                                        </div>
                                        <div class="form-group col-md-3">
                                            <label for="exampleInputName">Shipment Scope<span class="mandatory">*</span></label>
                                            <asp:Label ID="txtshipmentscope" runat="server" class="form-control"></asp:Label>
                                        </div>
                                        <div class="form-group col-md-3">
                                            <label for="exampleInputName">Remarks<span class="mandatory">*</span></label>
                                            <asp:TextBox ID="txtremarks" runat="server" class="form-control"  onkeydown="return (event.keyCode!=222);" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="clearfix"></div>
                                <div class="timeline-options">
                                    <h4 class="panel-title">Item Details</h4>
                                </div>
                                <div class="form-group col-md-3">
                                    <label for="exampleInputName">Item Name</label>
                                    <asp:DropDownList ID="ddlitemname" runat="server" class="form-control select2"
                                        OnSelectedIndexChanged="ddlitemname_SelectedIndexChanged" AutoPostBack="true">
                                    </asp:DropDownList>
                                </div>
                                <div class="form-group col-md-3">
                                    <label for="exampleInputName">HSN Code</label>
                                    <asp:Label ID="txthsn" runat="server" class="form-control"></asp:Label>
                                </div>
                                <div class="form-group col-md-3">
                                    <label for="exampleInputName">Tax Type</label>
                                    <asp:DropDownList ID="ddltaxtype" runat="server" class="form-control select2" AutoPostBack="true"
                                        OnSelectedIndexChanged="ddltaxtype_SelectedIndexChanged">
                                        <asp:ListItem Value="-1">--SELECT--</asp:ListItem>
                                        <asp:ListItem Value="T">T</asp:ListItem>
                                        <asp:ListItem Value="P">P</asp:ListItem>
                                        <asp:ListItem Value="E">E</asp:ListItem>
                                        <asp:ListItem Value="R">R</asp:ListItem>
                                        <asp:ListItem Value="N">N</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="form-group col-md-3">
                                    <label for="exampleInputName">Currency</label>
                                    <asp:DropDownList ID="ddlcurrency" runat="server" class="form-control">
                                        <asp:ListItem Value="--SELECT--">--SELECT--</asp:ListItem>
                                        <asp:ListItem Value="INR">INR</asp:ListItem>
                                        <asp:ListItem Value="USD">USD</asp:ListItem>
                                        <asp:ListItem Value="EURO">EURO</asp:ListItem>
                                        <asp:ListItem></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="form-group col-md-3">
                                    <label for="exampleInputName">Exchange Rate</label>
                                    <asp:TextBox ID="txtexchangerate" runat="server" class="form-control" AutoPostBack="true" Text="1.00" OnTextChanged="txtexchangerate_TextChanged"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server"
                                        FilterMode="ValidChars" FilterType="Custom,Numbers"
                                        TargetControlID="txtexchangerate" ValidChars="0123456789.">
                                    </cc1:FilteredTextBoxExtender>
                                </div>
                                <div class="form-group col-md-3">
                                    <label for="exampleInputName">Rate</label>
                                    <asp:TextBox ID="txtamount" runat="server" Text="0.00" class="form-control" AutoPostBack="true" OnTextChanged="txtexchangerate_TextChanged"></asp:TextBox>
                                      <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server"
                                        FilterMode="ValidChars" FilterType="Custom,Numbers"
                                        TargetControlID="txtamount" ValidChars="0123456789.">
                                    </cc1:FilteredTextBoxExtender>
                                </div>
                                <div class="form-group col-md-3">
                                    <label for="exampleInputName">Non-GST Exempt Value</label>
                                    <asp:Label ID="txtnongstvalue" runat="server" Text="0.00" class="form-control"></asp:Label>
                                </div>
                                <div class="form-group col-md-3">
                                    <label for="exampleInputName">Taxable Value</label>
                                    <asp:Label ID="txttaxablevalue" runat="server" Text="0.00" class="form-control"></asp:Label>
                                </div>
                                <div class="form-group col-md-3">
                                    <label for="exampleInputName">GST Type</label>
                                    <asp:DropDownList ID="ddlgsttype" runat="server" class="form-control select2"
                                        OnSelectedIndexChanged="ddlgsttype_SelectedIndexChanged" AutoPostBack="true">
                                    </asp:DropDownList>
                                </div>
                                <div class="form-group col-md-1">
                                    <label for="exampleInputName">CGST</label>
                                    <asp:Label ID="txtcgst" runat="server" Text="0.00" class="form-control"></asp:Label>
                                </div>
                                <div class="form-group col-md-2">
                                    <label for="exampleInputName">CGST Amount</label>
                                    <asp:Label ID="txtcgstamt" runat="server" Text="0.00" class="form-control"></asp:Label>
                                </div>
                                <div class="form-group col-md-1">
                                    <label for="exampleInputName">SGST</label>
                                    <asp:Label ID="txtsgst" runat="server" Text="0.00" class="form-control"></asp:Label>
                                </div>
                                <div class="form-group col-md-2">
                                    <label for="exampleInputName">SGST Amount</label>
                                    <asp:Label ID="txtsgstamt" runat="server"  Text="0.00" class="form-control"></asp:Label>
                                </div>
                                <div class="form-group col-md-1">
                                    <label for="exampleInputName">IGST</label>
                                    <asp:Label ID="txtigst" runat="server"  Text="0.00" class="form-control"></asp:Label>
                                </div>
                                <div class="form-group col-md-2">
                                    <label for="exampleInputName">IGST Amount</label>
                                    <asp:Label ID="txtigstamt" runat="server"  Text="0.00" class="form-control"></asp:Label>
                                </div>
                                <div class="form-group col-md-3">
                                    <label for="exampleInputName">Total GST</label>
                                    <asp:Label ID="txttotalgst" runat="server" Text="0.00" class="form-control"></asp:Label>
                                </div>
                                <div class="form-group col-md-3">
                                    <label for="exampleInputName">Net Amount</label>
                                    <asp:Label ID="txtnetamount" runat="server" Text="0.00" class="form-control"></asp:Label>
                                </div>
                                <div class="form-group col-md-4">
                                    <br />
                                    <asp:LinkButton ID="btnadd" runat="server" class="btn btn-success" OnClick="btnadd_Click">Add</asp:LinkButton>
                                </div>
                                <div class="form-group col-md-4">
                                    <asp:TextBox ID="txttotal" runat="server" Visible="false" class="form-control"></asp:TextBox>
                                </div>
                                <div class="form-group-row"></div>
                                <div class="col-md-12">
                                    <div class="row">
                                        <asp:Repeater ID="Repeater1" runat="server" EnableViewState="false">
                                            <HeaderTemplate>
                                                <table id="TblWeightList" class="display table">
                                                    <thead>
                                                        <tr>
                                                            <th>S.No</th>
                                                            <th>Item Name</th>
                                                            <th>HSN Code</th>
                                                            <th>Net Amount</th>
                                                            <th>Mode</th>
                                                        </tr>
                                                    </thead>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <tr>
                                                    <td><%# Container.ItemIndex + 1 %></td>
                                                    <td>
                                                        <asp:Label ID='lblitemname' runat="server" Text='<%# Eval("ItemName")%>'></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID='lblhsn' Text='<%# Eval("HSN_Code")%>' runat="server"></asp:Label>
                                                    </td>
                                                    <td runat="server" visible="false">
                                                        <asp:Label ID='lblamount' runat="server" Text=' <%# Eval("Amount")%>'></asp:Label>
                                                    </td>
                                                    <td runat="server" visible="false">
                                                        <%# Eval("Currency")%>
                                                        <asp:Label ID='lblcurrency' runat="server" Text='<%# Eval("Currency")%>'></asp:Label>
                                                    </td>
                                                    <td runat="server" visible="false">
                                                        <asp:Label ID='lblexchangerate' runat="server" Text='<%# Eval("Exchange_Rate")%>'></asp:Label>
                                                    </td>
                                                    <td runat="server" visible="false">
                                                        <asp:Label ID='lbltaxtype' runat="server" Text='<%# Eval("Tax_Type")%>'></asp:Label>
                                                    </td>
                                                    <td runat="server" visible="false">
                                                        <asp:Label ID='lblnongst' runat="server" Text='<%# Eval("Non_GST_Exempt_Value")%>'></asp:Label>
                                                    </td>
                                                    <td runat="server" visible="false">
                                                        <asp:Label ID='lbltaxvalue' runat="server" Text='<%# Eval("Taxable_Value")%>'></asp:Label>
                                                    </td>
                                                    <td runat="server" visible="false">
                                                        <asp:Label ID='lblgsttype' runat="server" Text='<%# Eval("GST_Type")%>'></asp:Label>
                                                    </td>
                                                    <td runat="server" visible="false">
                                                        <asp:Label ID='lblcgst' runat="server" Text='<%# Eval("CGST")%>'></asp:Label>
                                                    </td>
                                                    <td runat="server" visible="false">
                                                        <asp:Label ID='lblcgstamt' runat="server" Text='<%# Eval("CGST_Amount")%>'></asp:Label>
                                                    </td>
                                                    <td runat="server" visible="false">
                                                        
                                                        <asp:Label ID='lblsgst' runat="server" Text='<%# Eval("SGST")%>'></asp:Label>
                                                    </td>
                                                    <td runat="server" visible="false">
                                                        
                                                        <asp:Label ID='lblsgstamt' runat="server" Text='<%# Eval("SGST_Amount")%>'></asp:Label>
                                                    </td>
                                                    <td runat="server" visible="false">
                                                        
                                                        <asp:Label ID='lbligst' runat="server" Text='<%# Eval("IGST")%>'></asp:Label>
                                                    </td>
                                                    <td runat="server" visible="false">
                                                        
                                                        <asp:Label ID='lbligstamt' runat="server" Text='<%# Eval("IGST_Amount")%>'></asp:Label>
                                                    </td>
                                                    <td runat="server" visible="false">
                                                        
                                                        <asp:Label ID='lbltotgst' runat="server" Text='<%# Eval("Total_GST")%>'></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID='lblnetamt' runat="server" Text='<%# Eval("Net Amount")%>'></asp:Label>
                                                    </td>

                                                    <td>
                                                        <asp:LinkButton ID="btnEditGrid" class="btn btn-success btn-sm fa fa-pencil" runat="server" Visible="false"
                                                            Text="" OnCommand="GridEditClick" CommandArgument="Edit" CommandName='<%# Eval("ItemName")%>'>
                                                        </asp:LinkButton>
                                                        <asp:LinkButton ID="btnDeleteGrid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" OnCommand="GridDeleteClick"
                                                            Text="" OnClientClick="return confirm('Are you sure you want to delete this Item ?');" CommandArgument="Delete" CommandName='<%# Eval("ItemName")%>'> 
                                                        </asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </ItemTemplate>
                                            <FooterTemplate></table></FooterTemplate>
                                        </asp:Repeater>
                                    </div>
                                </div>
                                <!-- Button start -->
                                <div class="col-md-12">
                                    <div class="row">
                                        <div class="txtcenter">
                                            <div class="col-sm-11">
                                                <asp:Button ID="btnSave" class="btn btn-success" runat="server" Text="Save" ValidationGroup="Validate_Field" OnClick="btnSave_Click" />
                                                <%--<asp:Button ID="Button1" class="btn btn-primary" data-toggle="modal" data-target=".bs-example-modal-lg" runat="server" Text="View" />--%>
                                                <asp:Button ID="btnCancel" class="btn btn-danger" runat="server" Text="Cancel" OnClick="btnCancel_Click" />
                                                <asp:Button ID="btnClear" class="btn btn-success" runat="server" Text="Clear" OnClick="btnClear_Click" />

                                            </div>

                                        </div>
                                    </div>
                                </div>
                                <!-- Button end -->
                            </div>
                    </div>
                    <div class="form-group row"></div>
                    </form>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

