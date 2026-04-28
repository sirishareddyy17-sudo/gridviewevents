<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="gridviewevents.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table>
                     <tr>
         <td>
             Username:<asp:TextBox ID="txtUsername" runat="server" ></asp:TextBox>
             <asp:RequiredFieldValidator ID="rfvusername" runat="server" ControlToValidate="txtusername"
                 ErrorMessage="please enter ur name" ForeColor="Red"></asp:RequiredFieldValidator>
             </td>
         </tr>
         <tr>

         <td>
             Paasword:<asp:TextBox ID="txtPassword" runat="server"></asp:TextBox>
             <asp:RequiredFieldValidator ID="rfvpassword" runat="server" ControlToValidate="txtpassword"
                 ErrorMessage="please enter ur password" ForeColor="Red"></asp:RequiredFieldValidator>


         </td>
     </tr>
         
         <tr>
             <td>
                 <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" />
             </td>
         </tr>
         
         <tr>
    <td>
        Search<asp:TextBox ID="txtSearch" runat="server"></asp:TextBox>
    </td>
</tr>
         <tr>
    <td>
        <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
    </td>
</tr>
                <tr>
                    <td>
                        <asp:GridView ID="grdData" runat="server" AutoGenerateColumns="false"
                            DataKeyNames="UID"  PageSize="5"
                            AllowPaging="true"
                            OnPageIndexChanging="grdData_PageIndexChanging"
                            OnRowEditing="grdData_RowEditing"
                            OnRowCancelingEdit="grdData_RowCancelingEdit"
                            OnRowUpdating="grdData_RowUpdating" OnRowDeleting="grdData_RowDeleting">
                        <Columns>
                            <asp:TemplateField HeaderText="Username">
            <ItemTemplate>
                <asp:Label ID="lblUsername" runat="server"
                    Text='<%# Bind("Username") %>'></asp:Label>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtUsername" runat="server"
                    Text='<%# Bind("Username") %>'></asp:TextBox>
            </EditItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Password">
            <ItemTemplate>
                <asp:Label ID="lblPassword" runat="server"
                    Text='<%# Bind("Password") %>'></asp:Label>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtPassword" runat="server"
                    Text='<%# Bind("Password") %>'></asp:TextBox>
            </EditItemTemplate>
        </asp:TemplateField>
                            <asp:TemplateField HeaderText="Actions">
                                <ItemTemplate>
                                    <asp:Button ID="btnEdit" runat="server" Text="Edit"
                                        CommandName="Edit" />
                                    <asp:Button ID="btnDelete" runat="server" Text="Delete"
    CommandName="Delete" />
                                </ItemTemplate>
                                <EditItemTemplate>
                                                            
                                <asp:Button ID="btnUpdate" runat="server" Text="Update"
                                    CommandName="Update" />
                                <asp:Button ID="btnCancel" runat="server" Text="Cancel"
CommandName="Cancel" />
                            
                       
                                </EditItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                            </asp:GridView>
                       
                        
                        
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
