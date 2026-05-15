<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Copy_Of_array.aspx.cs" Inherits="Copy_Of_array" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        <asp:Label ID="LblOriginal" runat="server"></asp:Label>
        <asp:Label ID="Lblcopy" runat="server"></asp:Label>
        <asp:Button ID="Button1" runat="server" OnClick="Array_copy" Text="Create Copy" />
    
    </div>
    </form>
</body>
</html>
