app.config
    (['$routeProvider', '$locationProvider',

        function ($routeProvider, $locationProvider) {
            $routeProvider
                .when('/', {
                    title: 'DASHBOARD',
                    templateUrl: '/Home/DashBoard',
                    caseInsensitiveMatch: true,
                    controller: function ($scope, $http, $rootScope) {
                        document.getElementById("mySidenav").style.width = "0";
                       
                    }
                })

                .when('/DashBoard', {
                    title: 'DASHBOARD',
                    templateUrl: '/Home/DashBoard',
                    caseInsensitiveMatch: true,
                    controller: function ($scope, $http, $rootScope) {
                        document.getElementById("mySidenav").style.width = "0";

                    }
                })
                .when('/Branch', {
                    title: 'Branch',
                    templateUrl: '/Manage/Branchs/Branch',
                    caseInsensitiveMatch: true,

                    controller: function ($scope, $http, $routeParams, /*$location*/ $rootScope) {
                       // $event.preventDefault();
                        document.getElementById("mySidenav").style.width = "0";
                        $scope.maxsize = 5;
                        $scope.totalcount = 0;
                        $scope.Search = {};
                        $scope.Search.pageIndex = 1;
                        $scope.Search.pageSize = 5;
                        $scope.numPages = 10;
                        $scope.Branches = {};
                        $scope.GetAllBranchNamesAndCodes = function () {

                            $http({
                                method: 'GET',
                                url: '/Manage/Branchs/GetAllBrancNamesAndCodes',
                                params: $scope.Search,
                            })
                                .then(function successCallback(result) {

                                    $scope.names = result.data.names;
                                    $scope.codes = result.data.codes;


                                }, function errorCallBack(error) {
                                    console.log(error);
                                });
                        }
                        $scope.LoadBranches = function () {
                            $scope.GetAllBranchNamesAndCodes();
                            $http({
                                method: 'GET',
                                url: '/Manage/Branchs/GetAllBranchs',
                                params: $scope.Search,
                            })
                                .then(function successCallback(result) {
                                    $scope.Branches = result.data.data;
                                   // $scope.totalcount = 10;
                                    $scope.totalcount = result.data.totalcount;
                                 
                                    if ($scope.totalcount == 0)
                                        $scope.CreateBranch();

                                }, function errorCallBack(error) {
                                    console.log(error);
                                });
                        }
                        $scope.LoadBranches();
                  
                        $scope.OnStatusChange = function () {
                           
                            $scope.LoadBranches()
                          
                        }
                        $scope.pagechanged = function () {
                            $scope.LoadBranches();
                           /* $scope.OnStatusChange();*/
                        }
                        $scope.changePageSize = function () {
                            $scope.pageIndex = 1;
                            $scope.LoadBranches();
                            //$scope.OnStatusChange();
                        }
                        $scope.OnNameChange = function (name) {

                            $scope.Search.Name = name;
                        }
                        $scope.OnCodeChange = function (code) {

                            $scope.Search.Code = code;
                        }
                        $scope.CreateBranch = function () {
                            $scope.CreateUpdate = {};
                            $scope.CreateUpdate.id = 0;

                            $('#CreateUpdateBranch').modal("show");
                            document.getElementById("NameText").focus();
                          
                        }
                        $scope.EditBranch = function (branch) {
                            $scope.CreateUpdate = branch;

                            $('#CreateUpdateBranch').modal("show");
                            document.getElementById("NameText").focus();
                        }
                        $scope.SaveBranch = function () {

                            $('#CreateUpdateBranch').modal("hide");

                            document.getElementById("CreateBranchButton").disabled = true;
                            document.getElementById("UpdateBranchButton").disabled = true;

                                $http({
                                    method: 'POST',
                                    url: '/Manage/Branchs/SaveUpdateBranch',
                                    params: $scope.CreateUpdate
                                })
                                    .then(function successCallBack(result) {

                                        $scope.SuccessMessage = result.data.message;
                                        $scope.ShowSaveSuccess = true;

                                        setTimeout(() => { 
                                           
                                            $scope.LoadBranches();
                                            $scope.ShowSaveSuccess = false;
                                            $scope.SuccessMessage = result.data.message;
                                            document.getElementById("CreateBranchButton").disabled = false;
                                            document.getElementById("UpdateBranchButton").disabled = false;
                                           
                                        }, 500);
                                      
                                      
                                    }, function errorCallBack(error) {
                                        console.log(error)
                                    });
                        }
                        $scope.DeleteBranch = function () {
                           
                            $('#BranchDelete').modal("hide");
                            document.getElementById("DeleteBranchButton").disabled = true;
                            var id = $scope.deleteBranchId;

                            $http({
                                method: 'Post',
                                url: '/Manage/Branchs/DeleteBranch?id=' + id,

                            }).then(function successCallback(result) {
                                if (result.data.data = "Success") {
                                    $scope.ShowDeleteSuccess = true;
                                    $scope.SuccessMessage = result.data.message;
                                    setTimeout(() => {  // wait for 20sec
                                       $scope.LoadBranches();
                                        $scope.ShowDeleteSuccess = false;
                                        document.getElementById("DeleteBranchButton").disabled = false;
                                    }, 500);
                                   

                                 

                                }

                            },
                                function errorCallBack(error) {
                                    console.log(error);
                                });

                        }
                    
                        $scope.ShowDeletePopUp = function (x) {
                            $scope.deleteBranchId = x.id;
                            $('#BranchDelete').modal("show");
                            document.getElementById("CancelDelete").focus();
                        }
                        $scope.CancelDeletePopUp = function () {
                            document.getElementById('BranchDelete').style.display = 'none'
                            $scope.deleteBranchId = 0;
                        }
                        $scope.ClearBranches = function () {
                            $scope.LoadBranches();
                            $scope.Search.Name = "";
                            $scope.Search.Code = "";
                              }
                        $scope.DownloadExcel = function () {


                            window.open('/Manage/Projects/ExportToExcel');

                        }
                        $scope.OnOrderChange = function (name) {

                            $scope.NameFilter = name;
                        }
                        //$scope.InitialLoadBranches = function () {
                        //    $scope.LoadBranches();
                        //    if ($scope.totalcount == 0)
                        //        $scope.CreateBranch();
                        //}
                        //$scope.InitialLoadBranches();
                    }
                })
                .when('/BranchDetail', {
                    title: 'BranchDetail',
                    templateUrl: '/Manage/BranchDetails/BranchDetail',
                    caseInsensitiveMatch: true,

                    controller: function ($scope, $http, $routeParams, /*$location*/ $rootScope) {
                        // $event.preventDefault();
                        document.getElementById("mySidenav").style.width = "0";
                        $scope.maxsize = 5;
                        $scope.totalcount = 0;
                        $scope.Search = {};
                        $scope.Search.pageIndex = 1;
                        $scope.Search.pageSize = 5;
                        $scope.numPages = 10;
                        $scope.CreateUpdate = {};
                        $scope.LoadBrancheDetailsNamesAndCodes = function () {
                            $http({
                                method: 'GET',
                                url: '/Manage/BranchDetails/GetAllBranchDetailNamesAndCodes',
                                params: $scope.Search,
                            })
                                .then(function successCallback(result) {
                                    $scope.names = result.data.names;
                                    $scope.codes = result.data.codes;

                                }, function errorCallBack(error) {
                                    console.log(error);
                                });
                        }
                        $scope.LoadBrancheDetails = function () {
                            $scope.LoadBrancheDetailsNamesAndCodes();
                            $http({
                                method: 'GET',
                                url: '/Manage/BranchDetails/GetAllBranchDetails',
                                params: $scope.Search,
                            })
                                .then(function successCallback(result) {
                                    $scope.BranchDetails = result.data.data;
                                    $scope.totalcount = result.data.totalcount;
                                    

                                }, function errorCallBack(error) {
                                    console.log(error);
                                });
                        }

                        $scope.OnStatusChange = function () {

                            $scope.LoadBrancheDetails();

                        }
                        $scope.pagechanged = function () {
                            $scope.LoadBrancheDetails();
                        }
                        $scope.changePageSize = function () {
                            $scope.pageIndex = 1;
                           // $scope.OnStatusChange();
                            $scope.LoadBrancheDetails();
                        }
                        $scope.OnNameChange = function (name) {

                            $scope.Search.ProductName = name;
                        }
                        $scope.OnCodeChange = function (code) {

                            $scope.Search.ProductCode = code;
                        }
                        $scope.CreateBranchDetail = function () {
                            $scope.CreateUpdate = {};
                            $scope.CreateUpdate.id = 0;
                            $('#CreateUpdateBranchDetail').modal("show");
                            document.getElementById("NameText").focus();

                        }
                        $scope.EditBranchDetail = function (branch) {
                            $scope.CreateUpdate = branch;

                            $('#CreateUpdateBranchDetail').modal("show");
                            document.getElementById("NameText").focus();
                        }
                        $scope.SaveBranchDetail = function () {

                            $('#CreateUpdateBranchDetail').modal("hide");

                            document.getElementById("CreateBranchDetailButton").disabled = true;
                            document.getElementById("UpdateBranchDetailButton").disabled = true;

                            $http({
                                method: 'POST',
                                url: '/Manage/BranchDetails/SaveUpdateBranchDetail',
                                params: $scope.CreateUpdate
                            })
                                .then(function successCallBack(result) {

                                    $scope.SuccessMessage = result.data.message;
                                    $scope.ShowSaveSuccess = true;

                                    setTimeout(() => {

                                        $scope.LoadBrancheDetails();
                                        $scope.ShowSaveSuccess = false;
                                        $scope.SuccessMessage = result.data.message;
                                        document.getElementById("CreateBranchDetailButton").disabled = false;
                                        document.getElementById("UpdateBranchDetailButton").disabled = false;

                                    }, 500);


                                }, function errorCallBack(error) {
                                    console.log(error)
                                });
                        }
                        $scope.DeleteBranchDetail = function () {

                            $('#BranchDetailDelete').modal("hide");
                            document.getElementById("DeleteBranchDetailButton").disabled = true;
                            var id = $scope.deleteBranchDetailId;

                            $http({
                                method: 'Post',
                                url: '/Manage/BranchDetails/DeleteBranchDetail?id=' + id,

                            }).then(function successCallback(result) {
                                if (result.data.data = "Success") {
                                    $scope.ShowDeleteSuccess = true;
                                    $scope.SuccessMessage = result.data.message;
                                    setTimeout(() => {  // wait for 20sec
                                        $scope.LoadBrancheDetails();
                                        $scope.ShowDeleteSuccess = false;
                                        document.getElementById("DeleteBranchDetailButton").disabled = false;
                                    }, 500);




                                }

                            },
                                function errorCallBack(error) {
                                    console.log(error);
                                });

                        }
                 
                        $scope.ShowDeletePopUp = function (x) {
                            $scope.deleteBranchDetailId = x.id;
                            $('#BranchDetailDelete').modal("show");
                            document.getElementById("CancelDelete").focus();
                        }
                        $scope.CancelDeletePopUp = function () {
                            document.getElementById('BranchDetailDelete').style.display = 'none'
                            $scope.deleteBranchDetailId = 0;
                        }
                        $scope.ClearBranchDetailes = function () {
                            $scope.LoadBrancheDetails();
                            $scope.Search.ProductName = "";
                            $scope.Search.ProductCode = "";
                            $scope.Search.BranchId = 0;
                            document.getElementById("CreateBranchId").selectedIndex =1;
                        }
                        $scope.DownloadExcel = function () {


                            window.open('/Manage/Projects/ExportToExcel');

                        }
                        $scope.OnOrderChange = function (name) {

                            $scope.NameFilter = name;
                        }
                        $scope.OnBranchChange = function () {
                            $scope.LoadBrancheDetails();

                           
                        }
                    }
                })
        }
    ])   