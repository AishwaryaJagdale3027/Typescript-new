<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Home.aspx.cs" Inherits="Home" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <table class="auto-style1">
            <tr>
                <td>
                    <asp:Label ID="LblReverse" runat="server" Text="Reversed"></asp:Label>
                    <asp:Button ID="Button5" runat="server" OnClick="Reverse_Click" Text="Reverse_No" />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Button ID="Button7" runat="server" OnClick="Sum_Click" Text="Sum_of_elements" />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Button ID="Merged_Array_Click" runat="server" OnClick="Merged_Array_Click_Click" Text="Merged" />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Button ID="Button8" runat="server" OnClick="Array_copy" Text="Create Copy" />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Button ID="Button9" runat="server" OnClick="Count_frequency" Text="Count_frequeny" />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Button ID="Button1" runat="server" OnClick="Min_Max" Text="MIn_Max" />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Button ID="Button2" runat="server" OnClick="Odd_Even_Click" Text="Odd_Even" />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Button ID="Button4" runat="server" OnClick="Sort_Click" Text="Desending_Order" />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Button ID="Button10" runat="server" OnClick="second_minium_Click" Text="Second_Minium" />
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;</td>
            </tr>
        </table>
    <div>
    
    </div>
    </form>
</body>
</html>
