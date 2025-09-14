export abstract class Constants {
    static readonly BASE_URL: string ="https://localhost:44357/";

    static readonly VERSION_API:String="1";
    static readonly API_URL: string = Constants.BASE_URL + 'api/V'+Constants.VERSION_API+'/';



    //base controller
    static readonly SETTINGS_API_URL: string = Constants.API_URL + 'Auth/';
    static readonly ADDRESS_BOOK_API_URL: string = Constants.API_URL + 'AddressBook/';
    static readonly JOBS_API_URL: string = Constants.API_URL + 'Jobs/';
    static readonly DEPARTMENT_API_URL: string = Constants.API_URL + 'Department/';
    static readonly GLOBAL_API_URL: string = Constants.API_URL + 'Global/';
    static readonly FILES_API_URL: string = Constants.API_URL + 'Files/';


    //auth
    static readonly LOGIN_API_URL: string = Constants.SETTINGS_API_URL + 'Login';
    static readonly REGISTER_API_URL: string = Constants.SETTINGS_API_URL + 'Register';
    static readonly CHECK_LOGIN_API_URL: string = Constants.SETTINGS_API_URL + 'CheckLogin';
    static readonly REFRESHTOKEN_LOGIN_API_URL: string = Constants.SETTINGS_API_URL + 'RefreshToken';
    static readonly LOGOUT_API_URL: string = Constants.SETTINGS_API_URL + 'Logout';



   //address book

    static readonly SEARCH_ADDRESS_BOOK_API_URL: string = Constants.ADDRESS_BOOK_API_URL + 'SearchAddressBooks';
    static readonly ADD_ADDRESS_BOOK_API_URL: string = Constants.ADDRESS_BOOK_API_URL + 'AddAddressBook';
    static readonly EDIT_ADDRESS_BOOK_API_URL: string = Constants.ADDRESS_BOOK_API_URL + 'EditAddressBook';
    static readonly GET_BYID_ADDRESS_BOOK_API_URL: string = Constants.ADDRESS_BOOK_API_URL + 'GetAddressBookById';
    static readonly DELETE_ADDRESS_BOOK_API_URL: string = Constants.ADDRESS_BOOK_API_URL + 'DeleteAddressBook';



    //department
    static readonly GET_BY_ID_DEPARTMENT_API_URL: string = Constants.DEPARTMENT_API_URL + 'GetDepartmentById';
    static readonly GET_ALL_DEPARTMENT_API_URL: string = Constants.DEPARTMENT_API_URL + 'GetAllDepartments';
    static readonly EDIT_DEPARTMENT_API_URL: string = Constants.DEPARTMENT_API_URL + 'EditDepartment';
    static readonly ADD_DEPARTMENT_API_URL: string = Constants.DEPARTMENT_API_URL + 'AddDepartment';
    static readonly Delete_DEPARTMENT_API_URL: string = Constants.DEPARTMENT_API_URL + 'DeleteDepartment';


    //jobs
    static readonly GET_BY_ID_JOBS_API_URL: string = Constants.JOBS_API_URL + 'GetJobById';
    static readonly GET_ALL_JOBS_API_URL: string = Constants.JOBS_API_URL + 'GetAllJobs';
    static readonly EDIT_JOBS_API_URL: string = Constants.JOBS_API_URL + 'EditJob';
    static readonly ADD_JOBS_API_URL: string = Constants.JOBS_API_URL + 'AddJob';
    static readonly Delete_JOBS_API_URL: string = Constants.JOBS_API_URL + 'DeleteJob';


    //global
    static readonly DDL_API_URL: string = Constants.GLOBAL_API_URL + 'GetDDl';




    //Files

    static readonly UPLOADS_API_URL: string = Constants.FILES_API_URL + 'Uploads';
    static readonly Excel_API_URL: string = Constants.ADDRESS_BOOK_API_URL + 'ExportExcel';


}