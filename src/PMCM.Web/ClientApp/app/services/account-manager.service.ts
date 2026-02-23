import { HttpClient} from '@angular/common/http';
import { Observable } from 'rxjs/Observable';
import { Injectable, Injector } from '@angular/core';
import { AppConfiguration } from "../app.config";
import { BaseDataService } from './base-data.service'
import { IUserInfoModel, IUserInfoPageModel, IUserInviteModel } from '../shared/models/user.model'
import { catchError } from 'rxjs/operators';
@Injectable()
export class AccountManagerService extends BaseDataService
{
    /*End points */
    private readonly _usersUrl: string = "accountmanager/users";
    private readonly _usersInviteUrl: string =  "accountmanager/users/invite";

    private readonly _userByUserNameUrl: string = "accountmanager/users/username";
    private readonly _currentUserUrl: string = "accountmanager/users/me";
    private readonly _currentUserPreferencesUrl: string = "accountmanager/users/me/preferences";
    private readonly _unblockUserUrl: string = "accountmanager/users/unblock";
    private readonly _blockUserUrl: string = "accountmanager/users/block";
   

    private readonly _rolesUrl: string = "accountmanager/roles";
    private readonly _roleByRoleNameUrl: string = "accountmanager/roles/name";
    private readonly _permissionsUrl: string = "accountmanager/permissions";

    /* properties */
    private baseActionUrl: string;
    
    /*end properties */
    /* constructor*/
    constructor(private _http: HttpClient, private appConfiguration: AppConfiguration)
    {
        super();
        this.baseActionUrl = appConfiguration.ServerWithApiUrl;
    }
    /* Methods */
    getUsers(page?: number, pageSize?: number): Observable<IUserInfoPageModel>
    {
        let endpointUrl = page && pageSize ? `${this._usersUrl}/${page}/${pageSize}` : this._usersUrl;
        return this._http.get<IUserInfoPageModel>(this.baseActionUrl + endpointUrl)
            .pipe(catchError(this.handleError));
        //.catch(this.handleError);
    }

    getUser(userId?: string)
    {
        
    }

    getUserAndRoles(userId?: string)
    {
        //return Observable.forkJoin(
        //    this.accountEndpoint.getUserEndpoint<User>(userId),
        //    this.accountEndpoint.getRolesEndpoint<Role[]>());
    }

    getUsersAndRoles(page?: number, pageSize?: number)
    {

        //return Observable.forkJoin(
        //    this.accountEndpoint.getUsersEndpoint<User[]>(page, pageSize),
        //    this.accountEndpoint.getRolesEndpoint<Role[]>());
    }

    unblockUser(userId: string) {    
        return this._http.put<void>(this.baseActionUrl + this._unblockUserUrl + '/' + userId, userId)
            .pipe(catchError(this.handleError));
    }

    blockUser(userId: string): Observable<void>{     
        return this._http.put<void>(this.baseActionUrl + this._blockUserUrl + '/' + userId, userId)
           .pipe(catchError(this.handleError));
    }

    DeleteUser(userId: string): Observable<void> {
        return this._http.delete<void>(this.baseActionUrl + this._usersUrl+'/'+userId)
            .pipe(catchError(this.handleError));
    }

    InviteUsers(model: IUserInviteModel ): Observable<void>
    {
        return this._http.post<void>(this.baseActionUrl + this._usersInviteUrl, model)
            .pipe(catchError(this.handleError));
    }
    get currentUser()
    {
        return "";
    }
}