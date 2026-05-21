<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MainPage.aspx.cs" Inherits="StudentsManagementProject._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <main>
        <div class="main-div">
            <a href="CreateStudent.aspx" class="main-button">Create student</a>
        </div>

        <br />
        <div class="main-div">
            <a href="CreateCollegeStudent.aspx" class="main-button">Create college student</a>
        </div>
        
        <br />
        <div class="main-div">
            <a href="GetIDForUpdate.aspx" class="main-button">Update student</a>
        </div>

        <br />
        <div class="main-div">
            <a href="GetIDForDisplay.aspx" class="main-button">Display student</a>
        </div>
    </main>
    
</asp:Content>
