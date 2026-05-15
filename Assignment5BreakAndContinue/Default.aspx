<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        Inventory Scanner</div>
        <asp:Button ID="Button1" runat="server" OnClick="Innventory_Scan" Text="Scan_Tickit" />
        <br />
        <asp:Label ID="LblResut" runat="server" Text="Result ="></asp:Label>
    </form>
</body>
</html>
