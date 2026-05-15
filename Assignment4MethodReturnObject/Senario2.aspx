<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Senario2.aspx.cs" Inherits="Senario2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 100%;
            border: 1px solid #800000;
        }
        .auto-style2 {
            width: 317px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        <table class="auto-style1">
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="Label1" runat="server" Text="Student Details"></asp:Label>
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label runat="server" Text="Name"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="LblStuName" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label runat="server" Text="RollNo "></asp:Label>
                </td>
                <td>
                    <asp:Label ID="LblRollNo" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label runat="server" Text="Grade"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="LblGrade" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="auto-style2">Display Details</td>
                <td>
                    <asp:Button ID="Button1" runat="server" OnClick="StudentDetails" Text="Student Data" />
                </td>
            </tr>
        </table>
    
    </div>
    </form>
</body>
</html>
