<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="GetIDForUpdate.aspx.cs" Inherits="StudentsManagementProject.GetIDForUpdate" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main aria-labelledby="title">
        <span class="text">What is the student's ID?</span> 
        <br />
        <input type="text" id="txtID" runat="server" maxlength="50" class="text_input" />

        <br />
        <input type="submit" value="Go To Update Page" class="submit_button" />

        <br />
        <div class="main-div">
            <a href="MainPage.aspx" class="main-button">Go To MainPage</a>
        </div>
    </main>
</asp:Content>
