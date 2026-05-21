<%@ Page Title="Contact" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CreateStudent.aspx.cs" Inherits="StudentsManagementProject.CreateStudent" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main aria-labelledby="title">
        <span class="text">Name:</span> 
        <br />
        <input type="text" id="txtName" runat="server" maxlength="50" class="text_input" />

        <br />
        <span class="text">ID:</span> 
        <br />
        <input type="text" id="txtID" runat="server" maxlength="50" class="text_input" />

        <br />
        <span class="text">Age:</span> 
        <br />
        <input type="text" id="txtAge" runat="server" maxlength="50" class="text_input" />

        <br />
        <input type="submit" value="Create" class="submit_button" />

        <br />
        <div class="main-div">
            <a href="MainPage.aspx" class="main-button">Go To MainPage</a>
        </div>
    </main>
</asp:Content>
