<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="PerfectGame._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card-group contact-group">
        <div class="card contact-form">
            <div class="card-header">
                <h4>Add Contact</h4>
            </div>
            <div class="card-body">
                <div>
                    <asp:RequiredFieldValidator ValidationGroup="val1" ID="reqFirst" CssClass="error" runat="server" ControlToValidate="txtFirst" ErrorMessage="This field is required."></asp:RequiredFieldValidator>
                </div>
                <div class="input-group mb-3">
                    <div class="input-group-prepend">
                        <asp:Label ID="lblFirst" CssClass="input-group-text" runat="server">First Name</asp:Label>
                    </div>
                    <asp:TextBox ID="txtFirst" CssClass="form-control" runat="server"></asp:TextBox>

                </div>

                <div>
                    <asp:RequiredFieldValidator ValidationGroup="val1" ID="reqLast" CssClass="error" runat="server" ControlToValidate="txtLast" ErrorMessage="This field is required."></asp:RequiredFieldValidator>
                </div>
                <div class="input-group mb-3">
                    <div class="input-group-prepend">
                        <asp:Label ID="lblLast" CssClass="input-group-text" runat="server">Last Name</asp:Label>
                    </div>
                    <asp:TextBox ID="txtLast" CssClass="form-control" runat="server"></asp:TextBox>


                </div>

                <div>
                    <asp:RequiredFieldValidator ValidationGroup="val1" ID="reqEmail" CssClass="error" runat="server" ControlToValidate="txtEmail" ErrorMessage="This field is required."></asp:RequiredFieldValidator>
                </div>
                <div class="input-group mb-3">
                    <div class="input-group-prepend">
                        <asp:Label ID="lblEmail" CssClass="input-group-text" runat="server">Email</asp:Label>
                    </div>
                    <asp:TextBox ID="txtEmail" CssClass="form-control" runat="server"></asp:TextBox>

                </div>

                <div>
                    <asp:RequiredFieldValidator ValidationGroup="val1" ID="reqPhone" CssClass="error" runat="server" ControlToValidate="txtPhone" ErrorMessage="This field is required."></asp:RequiredFieldValidator>
                </div>
                <div class="input-group mb-3">
                    <div class="input-group-prepend">
                        <asp:Label ID="lblPhone" CssClass="input-group-text" runat="server">Phone</asp:Label>
                    </div>
                    <asp:TextBox ID="txtPhone" CssClass="form-control" runat="server"></asp:TextBox>

                </div>

                <div class="input-group mb-3">
                    <div class="input-group-prepend">
                        <asp:Label ID="lblALtPhone" CssClass="input-group-text" runat="server">Alternate Phone</asp:Label>
                    </div>
                    <asp:TextBox ID="txtAltPhone" CssClass="form-control" runat="server"></asp:TextBox>
                </div>
                <asp:HiddenField ID="hdnId" runat="server" />
            </div>

            <div class="card-footer text-end">
                <asp:Button ValidationGroup="val1" ID="btnSave" runat="server" CssClass="btn btn-success" Text="Save" OnClick="btnSave_Click" />
                <asp:Button ID="btnDelete" runat="server" CssClass="btn btn-danger" Text="Delete" OnClick="btnDelete_Click" />
            </div>
        </div>

        <div class="card contact-list">
            <div class="card-header">
                <h4>Contacts</h4>
            </div>
            <div class="card-body">
                <asp:GridView ID="gvList" runat="server" OnSelectedIndexChanged="GvList_SelectedIndexChanged" AutoGenerateSelectButton="true" DataKeyNames="Id">
                    <Columns>
                        <asp:TemplateField HeaderText="Name" SortExpression="FirstName">
                            <ItemTemplate>
                                <asp:Label ID="gvLabel" runat="server" Text='<%# Bind("LastName") %>'></asp:Label>,
            <asp:Label ID="gvLabelFirst" runat="server" Text='<%# Bind("FirstName") %>'></asp:Label>
                                <asp:HiddenField ID="gvHdnId" runat="server" Value='<%# Bind("Id") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Email" HeaderText="Email" SortExpression="Email" />
                        <asp:BoundField DataField="Phone" HeaderText="Phone" SortExpression="Phone" />
                        <asp:BoundField DataField="AlternatePhone" HeaderText="AlternatePhone" SortExpression="AlternatePhone" />
                    </Columns>
                </asp:GridView>
            </div>
            <div class="card-footer text-end">
                <asp:Button ID="btnExport" runat="server" Text="Export" CssClass="btn btn-primary" OnClick="btnExport_Click" />
            </div>
        </div>
    </div>
</asp:Content>
