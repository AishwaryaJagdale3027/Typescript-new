<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Vending_machine.aspx.cs" Inherits="Vending_machine" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 70%;
            height: 119px;
        }
        .auto-style2 {
            height: 23px;
            width: 266px;
        }
        .auto-style3 {
            height: 23px;
            width: 244px;
        }
        .auto-style4 {
            width: 244px;
        }
        .auto-style5 {
            width: 266px;
        }
        .auto-style6 {
            height: 23px;
        }
        .auto-style7 {
            width: 70%;
            height: 82px;
            border: 2px solid #800000;
        }
        .auto-style8 {
            width: 337px;
        }
        .auto-style9 {
            width: 337px;
            height: 25px;
        }
        .auto-style11 {
            width: 337px;
            height: 28px;
        }
        .auto-style12 {
            width: 667px;
        }
        .auto-style13 {
            width: 667px;
            height: 28px;
        }
        .auto-style14 {
            width: 667px;
            height: 25px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        <table class="auto-style1">
            <tr>
                <td class="auto-style5">PRODUCT</td>
                <td class="auto-style4">QUANTITY</td>
                <td>COST</td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="Label1" runat="server" Text="CUP_CAKE"></asp:Label>
                </td>
                <td class="auto-style3">
                    <asp:Label ID="LblCup_cake" runat="server" Text="20"></asp:Label>
                </td>
                <td class="auto-style6">
                    <asp:Label ID="Label9" runat="server" Text="30"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="auto-style5">
                    <asp:Label ID="Label2" runat="server" Text="SOFT_DRINKS"></asp:Label>
                </td>
                <td class="auto-style4">
                    <asp:Label ID="lblsoft_drinks" runat="server" Text="20"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="Label10" runat="server" Text="20"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="auto-style5">
                    <asp:Label ID="Label3" runat="server" Text="CHIPS"></asp:Label>
                </td>
                <td class="auto-style4">
                    <asp:Label ID="lblChips" runat="server" Text="20"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="Label11" runat="server" Text="10"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="Label4" runat="server" Text="ENERGY_BAR"></asp:Label>
                </td>
                <td class="auto-style3">
                    <asp:Label ID="lblEnergy_bar" runat="server" Text="20"></asp:Label>
                </td>
                <td class="auto-style6">
                    <asp:Label ID="Label12" runat="server" Text="10"></asp:Label>
                </td>
            </tr>
        </table>
    
    </div>
        <table cellpadding="2" class="auto-style7">
            <tr>
                <td class="auto-style8">
                    <asp:Label ID="LblProductName" runat="server" Text="Enter product"></asp:Label>
                </td>
                <td class="auto-style12">
                    <asp:TextBox ID="TxtProduct_name" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="auto-style11">
                    <asp:Label ID="lblQantity" runat="server" Text="Quantity"></asp:Label>
                </td>
                <td class="auto-style13">
                    <asp:TextBox ID="TxtQuantity" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="auto-style8">
                    <asp:Label ID="lblPrice" runat="server" Text="Enter Total Price"></asp:Label>
                </td>
                <td class="auto-style12">
                    <asp:TextBox ID="TxtPrice" runat="server" Enabled="False"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="auto-style9">
                    <asp:Label ID="Label16" runat="server" Text="Result"></asp:Label>
                </td>
                <td class="auto-style14">
                    <asp:Label ID="LblResult" runat="server" Text="Label"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="auto-style9">
                    <asp:Label ID="Label17" runat="server" Text="Buy Product"></asp:Label>
                </td>
                <td class="auto-style14">
                    <asp:Button ID="Button1" runat="server" OnClick="BuyProduct_Click" Text="Buy_Product" />
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
