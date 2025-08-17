<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="NowPlayingPage.aspx.cs" Inherits="LO1EyeMaxCinemas.NowPlayingPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <!-- DataSource -->
        <asp:ObjectDataSource runat="server" ID="odsNowPlayingMovies"
            TypeName="LO1EyeMaxLib.MovieLogic.MovieUtils.MovieUtilities" OldValuesParameterFormatString="original_{0}"
            SelectMethod="NowPlayingMovie"></asp:ObjectDataSource>

        <asp:ObjectDataSource runat="server" ID="odsRandomMovieFacts"
            TypeName="LO1EyeMaxLib.MovieLogic.FactUtils.FactUtilities"
            SelectMethod="Select"
            OldValuesParameterFormatString="original_{0}">
        </asp:ObjectDataSource>
        <!-- End Of DataSource -->

        <!-- UI -->
        <h4>Movie Minute Facts</h4>
        <h5>New Facts Every Minute</h5>
        <asp:Timer runat="server" ID="TimerMovieFacts" Interval="10000" OnTick="TimerMovieFacts_Tick"></asp:Timer>

        <asp:Label runat="server" ID="lblDebug"></asp:Label>

        <asp:UpdatePanel runat="server">
         <Triggers>
             <asp:AsyncPostBackTrigger ControlID="TimerMovieFacts" />
         </Triggers>

         <ContentTemplate>

             <asp:ListView runat="server" ID="lvMovieFacts" 
                 DataSourceID="odsRandomMovieFacts">

                 <ItemTemplate>
                     <div class="row p-3 m-4 bg-primary text-white">
                         <p><%# Eval("FactText") %></p>
                     </div>
                 </ItemTemplate>
             </asp:ListView>

         </ContentTemplate>
     </asp:UpdatePanel>

        <asp:GridView runat="server" DataSourceID="odsNowPlayingMovies" ID="grdNowPlayingMovies"
            AutoGenerateColumns="false" CssClass="table table-dark table-hover">
            <Columns>
                <asp:BoundField DataField="Title" HeaderText="Movie Title" />
                <asp:BoundField DataField="Director" HeaderText="Director" />
                <%--DataFormatString removes the timestamp from the date--%>
                <%--ItemStyle-Width sets a percentage width for the column--%>
                <asp:BoundField DataField="DateReleased" HeaderText="Release Date" DataFormatString="{0:D}" />
                <asp:BoundField DataField="Description" HeaderText="Synopsis" />
                <asp:BoundField DataField="CategoryId" HeaderText="Category" />
                <asp:BoundField DataField="InTheaters" HeaderText="InTheaters" />
            </Columns>
        </asp:GridView>
        <!-- End Of UI -->
    </div>
</asp:Content>
