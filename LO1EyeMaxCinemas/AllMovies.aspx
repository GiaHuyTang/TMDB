<%@ Page Title="All Movies" Async="true" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AllMovies.aspx.cs" Inherits="LO1EyeMaxCinemas.AllMovies" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <script src="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/js/bootstrap.min.js"></script>
    <!-- Data Sources -->
    <asp:ObjectDataSource ID="odsMovies" runat="server"
        TypeName="LO1EyeMaxLib.MovieLogic.MovieUtils.MovieUtilities"
        SelectMethod="SelectAll" DataObjectTypeName="LO1EyeMaxLib.MovieLogic.MovieUtils.Movie"
        InsertMethod="AddNewMovie" OldValuesParameterFormatString="original_{0}"></asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsMoviesByCategory" runat="server"
        TypeName="LO1EyeMaxLib.MovieLogic.MovieUtils.MovieUtilities"
        SelectMethod="SelectByCategory" OldValuesParameterFormatString="original_{0}">
        <SelectParameters>
            <asp:ControlParameter ControlID="ddlCategories" Name="categoryId" PropertyName="SelectedValue" Type="Int32" DefaultValue="1" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsCategories" runat="server"
    TypeName="LO1EyeMaxLib.MovieLogic.CategoryUtils.CategoryUtilities"
    SelectMethod="GetCategories" OldValuesParameterFormatString="original_{0}"></asp:ObjectDataSource>


    <!-- end Data Sources -->

    <!-- UI Components -->
    <h1>EyeMax Cinemas Filmography</h1>
    <h1>Sort Movies by Category</h1>
    <asp:DropDownList ID="ddlCategories" runat="server" OnSelectedIndexChanged="ddlCategories_SelectedIndexChanged"
        DataSourceID="odsCategories" DataTextField="Description" DataValueField="Id" AutoPostBack="true">
    </asp:DropDownList>

    <asp:UpdatePanel runat="server">
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="ddlCategories" />
        </Triggers>

        <ContentTemplate>
            <asp:GridView runat="server" ID="grdMoviesByCategory"
                AutoGenerateColumns="false" CssClass="table table-dark table-hover">
                <Columns>
                    <asp:ImageField DataImageUrlField="ImageUrl" />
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
        </ContentTemplate>
    </asp:UpdatePanel>

    <br />
    <br />
    <button class="btn btn-dark" type="button"
        data-toggle="collapse" data-target="#collapseTarget" aria-expanded="true" arial-controls="collapseTarget">
        Click this to open the Add Movie form</button>
    <div class="collapse" id="collapseTarget">
        <asp:FormView ID="frnMovies" runat="server" DataSourceID="odsMovies" DefaultMode="Insert" OnItemInserted="frnMovies_ItemInserted">
            <%--Display records with ItemTemplate--%>


            <%--Insert records with InsertItemTemplate--%>
            <InsertItemTemplate>
                <%--Form fields for insert go here--%>
                <div class="form-group">
                    <label for="txtTitle">Title</label>
                    <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control"
                        Text='<%# Bind("Title") %>' />
                </div>

                <div class="form-group">
                    <label for="txtDirector">Director</label>
                    <asp:TextBox ID="txtDirector" runat="server" CssClass="form-control"
                        Text='<%# Bind("Director") %>' />
                </div>

                <div class="form-group">
                    <label for="txtDateReleased">Date Released</label>
                    <asp:TextBox ID="txtDateReleased" runat="server" CssClass="form-control" TextMode="Date"
                        Text='<%# Bind("DateReleased") %>' />
                </div>

                <div class="form-group">
                    <label for="txtDescription">Description</label>
                    <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control"
                        Text='<%# Bind("Description") %>' />
                </div>

                <div class="form-group">
                    <label for="ddlCategories">Category</label>
                    <asp:DropDownList ID="ddlCategories" runat="server"
                        DataSourceID="odsCategories"
                        DataTextField="Description"
                        DataValueField="Id"
                        SelectedValue='<%# Bind("CategoryId") %>'>
                    </asp:DropDownList>
                </div>

                <div class="form-group">
                    <asp:CheckBox ID="chkInTheaters" runat="server" CssClass="form-check-input"
                        Checked='<%# Bind("InTheaters") %>' />
                    <label for="chkInTheaters">In Theaters?</label>

                </div>

                <br />
                <asp:LinkButton ID="lnkInsert" CommandName="Insert" runat="server"
                    Text="Save New Movie" CssClass="btn btn-dark" />
                <asp:LinkButton ID="lnkCancel" CommandName="Cancel" runat="server"
                    Text="Cancel" CssClass="btn btn-dark" />
            </InsertItemTemplate>

        </asp:FormView>
    </div>
    <!-- end UI Components -->
</asp:Content>
