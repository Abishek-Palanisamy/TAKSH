<%@ Page Title="" Language="C#" MasterPageFile="~/MainPage.master" AutoEventWireup="true" CodeFile="JobMstSub.aspx.cs" Inherits="master_forms_Consignee" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script src='<%= ResolveUrl("../assets/js/master_list_jquery.min.js") %>'></script>
    <script src='<%= ResolveUrl("../assets/js/master_list_jquery-ui.min.js") %>'></script>
    <link href="<%= ResolveUrl("../assets/css/master_list_jquery-ui.css") %>" rel="stylesheet" type="text/css" />

    <style>
        .add-on .input-group-btn > .btn {
            border-left-width: 0;
            left: -2px;
            -webkit-box-shadow: inset 0 1px 1px rgba(0, 0, 0, 0.075);
            box-shadow: inset 0 1px 1px rgba(0, 0, 0, 0.075);
        }
        /* stop the glowing blue shadow */
        .add-on .form-control:focus {
            -webkit-box-shadow: none;
            box-shadow: none;
            border-color: #cccccc;
        }
    </style>
    <script type="text/javascript">
        //On UpdatePanel Refresh
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm != null) {
            prm.add_endRequest(function (sender, e) {
                if (sender._postBackSettings.panelsToUpdate != null) {
                    $('.date-picker').datepicker({ autoclose: true, format: 'dd/mm/yyyy' });
                    $('#example').dataTable();
                    $('.select2').select2();
                }
            });
        };
</script>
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
                                <h4 class="panel-title">Job</h4>
                            </div>
                        </div>
                        <form class="form-horizontal">
                            <div class="panel-body">
                                <div class="col-md-12">
                                    <div class="row">
                                        <div class="form-group col-md-4">
                                            <label for="exampleInputName">Job No <span class="mandatory">*</span></label>
                                            <asp:TextBox ID="txtjobno" class="form-control" runat="server" ></asp:TextBox>
                                        </div>
                                        <div class="form-group col-md-4">
                                            <label for="exampleInputName">Customer Name <span class="mandatory">*</span></label>
                                            <asp:DropDownList ID="ddlcustomername" runat="server" class="form-control"
                                                OnSelectedIndexChanged="ddlcustomername_SelectedIndexChanged" AutoPostBack="true">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="form-group col-md-4">
                                            <label for="exampleInputName">Address <span class="mandatory">*</span></label>
                                            <asp:TextBox ID="txtaddress" class="form-control" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-md-4">
                                            <label for="exampleInputName">City<span class="mandatory">*</span></label>
                                            <asp:TextBox ID="txtcity" class="form-control" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-md-4">
                                            <label for="exampleInputName">Place of Supply<span class="mandatory">*</span></label>
                                            <asp:TextBox ID="txtplace" class="form-control" runat="server" AutoComplete="off"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-md-4">
                                            <label for="exampleInputName">State<span class="mandatory">*</span></label>
                                            <asp:TextBox ID="txtstate" class="form-control" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-md-4">
                                            <label for="exampleInputName">GST No<span class="mandatory">*</span></label>
                                            <asp:TextBox ID="txtgstno" class="form-control" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-md-4">
                                            <label for="exampleInputName">PAN No<span class="mandatory">*</span></label>
                                            <asp:TextBox ID="txtpanno" class="form-control" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-md-4">
                                            <label for="exampleInputName">Customer Invoice No<span class="mandatory">*</span></label>
                                            <asp:TextBox ID="txtcustinvno" class="form-control" runat="server" AutoComplete="off"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-12">
                                    <div class="row">
                                        <div class="form-group col-md-4">
                                            <label for="exampleInputName">Consignee  <span class="mandatory">*</span></label>
                                            <asp:DropDownList ID="ddlconsignee" runat="server" class="form-control select2"
                                                OnSelectedIndexChanged="ddlconsignee_SelectedIndexChanged" AutoPostBack="true">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="form-group col-md-4">
                                            <label for="exampleInputName">Inco Terms<span class="mandatory">*</span></label>
                                            <asp:TextBox ID="txtincoterms" runat="server" class="form-control" AutoComplete="off"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-md-4">
                                            <label for="exampleInputName">Shipping Mode<span class="mandatory">*</span></label>
                                            <asp:DropDownList ID="ddlshippingmode" runat="server" class="form-control">
                                                <asp:ListItem Value="-Select-">--SELECT--</asp:ListItem>
                                                <asp:ListItem Value="AIR">AIR</asp:ListItem>
                                                <asp:ListItem Value="SEA">SEA</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-12">
                                    <div class="row">
                                        <div class="form-group col-md-4">
                                            <label for="exampleInputName">Commodity<span class="mandatory">*</span></label>
                                            <asp:TextBox ID="txtcommodity" runat="server" class="form-control" AutoComplete="off"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-md-4">
                                            <label for="exampleInputName">BL/AWB NO<span class="mandatory">*</span></label>
                                            <asp:TextBox ID="txtblawbno" class="form-control" runat="server" AutoComplete="off"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-md-4">
                                            <label for="exampleInputName">MBL/AWB Date<span class="mandatory">*</span></label>
                                            <asp:TextBox ID="txtmblawbdate" runat="server" class="form-control date-picker" AutoComplete="off"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-12">
                                    <div class="row">
                                        <div class="form-group col-md-4">
                                            <label for="exampleInputName">Carrier<span class="mandatory">*</span></label>
                                            <asp:TextBox ID="txtcarrier" runat="server" class="form-control" AutoComplete="off"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-md-4">
                                            <label for="exampleInputName">SB NO<span class="mandatory">*</span></label>
                                            <asp:TextBox ID="txtsbno" class="form-control" runat="server"  AutoComplete="off"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-md-4">
                                            <label for="exampleInputName">SB No Date<span class="mandatory">*</span></label>
                                            <asp:TextBox ID="txtsbnodate" runat="server" class="form-control date-picker"  AutoComplete="off"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-12">
                                    <div class="row">
                                        <div class="form-group col-md-4">
                                            <label for="exampleInputName">Packages<span class="mandatory">*</span></label>
                                            <asp:TextBox ID="txtpackages" class="form-control" runat="server" AutoComplete="off"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-md-4">
                                            <label for="exampleInputName">Volume<span class="mandatory">*</span></label>
                                            <asp:TextBox ID="txtvolume" class="form-control" runat="server" AutoComplete="off"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-md-4">
                                            <label for="exampleInputName">Net Weight<span class="mandatory">*</span></label>
                                            <asp:TextBox ID="txtnetweight" class="form-control" runat="server" AutoComplete="off"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-12">
                                    <div class="row">
                                        <div class="form-group col-md-4">
                                            <label for="exampleInputName">Gross Weight<span class="mandatory">*</span></label>
                                            <asp:TextBox ID="txtgrossweight" class="form-control" runat="server" AutoComplete="off"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-md-4">
                                            <label for="exampleInputName">Vessel/Voy<span class="mandatory">*</span></label>
                                            <asp:TextBox ID="txtvessel" class="form-control" runat="server" AutoComplete="off"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-md-4">
                                            <label for="exampleInputName">No of Container<span class="mandatory">*</span></label>
                                            <asp:TextBox ID="txtnoofcontainer" class="form-control" runat="server" AutoComplete="off"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-12">
                                    <div class="row">
                                        <div class="form-group col-md-4">
                                            <label for="exampleInputName">Container No<span class="mandatory">*</span></label>
                                            <asp:TextBox ID="txtcontainerno" class="form-control" onkeydown="return (event.keyCode!=222);" runat="server" AutoComplete="off"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-md-4">
                                            <label for="exampleInputName">Loading Port<span class="mandatory">*</span></label>
                                            <asp:TextBox ID="txtloadingport" class="form-control" runat="server" AutoComplete="off"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-md-4">
                                            <label for="exampleInputName">Destination<span class="mandatory">*</span></label>
                                            <asp:TextBox ID="txtdestination" class="form-control" runat="server" AutoComplete="off"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-12">
                                    <div class="row">
                                        <div class="form-group col-md-4">
                                            <label for="exampleInputName">Shipment Scope<span class="mandatory">*</span></label>
                                            <asp:DropDownList ID="ddlshipmentscope" runat="server" class="form-control">
                                                <asp:ListItem Value="-1">--SELECT--</asp:ListItem>
                                                <asp:ListItem Value="0">FF</asp:ListItem>
                                                <asp:ListItem Value="1">CHA</asp:ListItem>
                                                <asp:ListItem Value="2">FF+CHA</asp:ListItem>
                                            </asp:DropDownList>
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
                                                <asp:Button ID="btnCancel" class="btn btn-danger" runat="server" Text="Cancel" OnClick="btnCancel_Click" />
                                                <asp:Button ID="btnClear" class="btn btn-success" runat="server" Text="Clear" OnClick="btnClear_Click" />
                                            </div>
                                        </div>
                                    </div>
                                </div>

                            </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

