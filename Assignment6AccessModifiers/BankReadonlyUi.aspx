<%@ Page Language="C#" AutoEventWireup="true" CodeFile="BankReadonlyUi.aspx.cs" Inherits="BankReadonlyUi" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }
        .auto-style2 {
            width: 534px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        <table class="auto-style1">
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="Label1" runat="server" Text="Readonly Banking Account No"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="TxtAccNo" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="LblAccHolderName" runat="server" Text="AccHolder Name"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="TxtccName" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Button ID="AccountNo" runat="server" OnClick="AccountNo_Click" Text="Acc NO" />
                </td>
                <td>
                    <asp:Label ID="LblAccNo" runat="server"></asp:Label>&nbsp&nbsp;
                    <asp:Label ID="LblAccName" runat="server"></asp:Label>
                </td>
            </tr>
        </table>
    
    </div>
    </form>
</body>
</html>
