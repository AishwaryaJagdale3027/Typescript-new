<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Assignment1_Implement.aspx.cs" Inherits="Assignment1_Implement" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 100%;
            border: 2px solid #000080;
        }
        .auto-style2 {
            width: 211px;
        }
        .auto-style3 {
            margin-top: 0px;
        }
        .auto-style4 {
            width: 211px;
            height: 30px;
        }
        .auto-style5 {
            height: 30px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        <table class="auto-style1">
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="Label1" runat="server" Text="Q1"></asp:Label>
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="Label2" runat="server" Text="(-1 + 4 * 6)"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="LblC1" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="Label4" runat="server" Text="( 35+ 5 ) % 7"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="LblC2" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="Label3" runat="server" Text="14 + -4 * 6 / 11"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="LblC3" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="Label5" runat="server" Text="2 + 15 / 6 * 1 - 7 % 2"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="LblC4" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Button ID="Button1" runat="server" OnClick="Calculate_Click" Text="CALCULATE" />
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style2">Q2</td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="Label6" runat="server" Text="Num1"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="TxtNum1" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="Label7" runat="server" Text="Num2"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="TxtNum2" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Button ID="Button2" runat="server" OnClick="SwapTwoNo_Click" Text="Swap 2 Num" />
                </td>
                <td>
                    <asp:Label ID="LbSwap" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="Label8" runat="server" Text="Q3"></asp:Label>
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="Label11" runat="server" Text="Num3"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="TxtNum3" runat="server" CssClass="auto-style3"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="Label12" runat="server" Text="Num4"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="TxtNum4" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Button ID="Button3" runat="server" OnClick="Avg_Click" Text="AVG" />
                </td>
                <td>
                    <asp:Label ID="LblAvg" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="Label13" runat="server" Text="Q4"></asp:Label>
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style4">
                    <asp:Button ID="Button4" runat="server" OnClick="RectangleShape_Click" Text="RectangleShape" />
                </td>
                <td class="auto-style5">
                    <asp:Label ID="LblRectangle" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="auto-style4">
                    <asp:Label ID="Label14" runat="server" Text="Q5"></asp:Label>
                </td>
                <td class="auto-style5">&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style4">
                    <asp:Button ID="Button5" runat="server" OnClick="Positive_Negative_checked" Text="CheckType" />
                </td>
                <td class="auto-style5">
                    <asp:Label ID="LblCheck" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="auto-style4">&nbsp;</td>
                <td class="auto-style5">&nbsp;</td>
            </tr>
        </table>
    
    </div>
    </form>
</body>
</html>
