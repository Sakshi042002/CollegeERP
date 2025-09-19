<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="LoginFormWebApp.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Aimsr Login page</title>
    <style>
        body{
            text-align: center;
            margin-top:10rem;
            font-size: 1.8rem;
        }
        form{
            border:solid;
            border-radius:20px;
            margin-left:35%;
            margin-right:35%;
            padding-bottom:5%;
            background-color: cornflowerblue;
        }
        div{
            padding: 10px;
        }
        .btn-login{
            margin-left: 15%;
        }
        .checkbox{
            margin-left: 15%;
        }
        .t1{
            font-size: 1rem;
        }
    </style>
</head>
<body>
    <img src="../Image/logo.png" alt="profile_img">

    <form id="form1" runat="server">
        <div>
            <asp:Label ID="Label1" runat="server" Text="Login Form"></asp:Label>

        </div>
        <div>
            <asp:Label ID="Label2" runat="server" Text="Username"></asp:Label>
            <asp:TextBox ID="TextBox1" runat="server" Height="35px"></asp:TextBox>
        </div>
        <div>
            <asp:Label ID="Label3" runat="server" Text="Password"></asp:Label>
            <asp:TextBox ID="TextBox2" runat="server" TextMode="Password" Height="35px"></asp:TextBox>
        </div>
        <input class="checkbox" type ="checkbox" onchange="document.getElementById('TextBox2').type=checked? 'text': 'password'" />  
        <asp:Label  ID="Label4" runat="server" Text="Show Password" CssClass="t1"></asp:Label>
        <div>
            <asp:Button CssClass="btn-login" ID="Button1" runat="server" Text="Login" OnClick="Button1_Click" BackColor="#33CC33" ForeColor="White" Height="30px" Width="80px" />
            <asp:Button ID="Button2" runat="server" Text="Cancel" BackColor="Red" ForeColor="White" Height="30px" Width="80px" />
        </div>
    </form>
    <p>
&nbsp;</p>
</body>
</html>
