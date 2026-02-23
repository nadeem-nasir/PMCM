import { paginationModel} from './paginationModel'
export interface User {
    displayName: string;
    roles: string[];
}

export interface IUserInfoModel
{
     id: string;
     userName: string;
     fullName: string;
     email: string;
     jobTitle: string;
     phoneNumber: string;
     isEnabled: boolean;
     isLockedOut: boolean;
     roles: string[];
}

export interface IUserInfoPageModel
{
    results: IUserInfoModel[];
    pagingInfo: paginationModel;
}

export interface  IUserInviteModel 
{
    emails: string[];
}