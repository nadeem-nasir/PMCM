import { Component, OnInit, AfterViewInit, TemplateRef, ViewChild, Input, OnDestroy } from '@angular/core';
import { HttpClient, HttpResponse, HttpParams } from '@angular/common/http';

//import { takeUntil} from 'rxjs/add/operator/takeUntil';
//import { Subject } from 'rxjs/Subject';
import { Subscription } from 'rxjs/Subscription';
import { AccountManagerService } from '@app/services';
import { AppConfiguration } from "../../../app.config";
import { IUserInfoModel, IUserInfoPageModel } from '../../../shared/models/user.model';
import { Message } from 'primeng/components/common/api';
import { Location } from '@angular/common';
import { LazyLoadEvent } from 'primeng/components/common/lazyloadevent';

@Component({
    selector: 'users-list',
    templateUrl: './users-list.component.html',

})
export class UsersListComponent implements OnInit, OnDestroy {
    userList: IUserInfoPageModel;
    userListCache: IUserInfoPageModel;;
    //allRoles: Role[] = [];
    msgs: Message[] = [];
    errorMessage: string = "";
    loading: boolean = false;
    //private ngUnsubscribe: Subject<void> = new Subject<void>();
    subscription: Subscription;
    constructor(private location: Location, private accountManagerService: AccountManagerService, appConfiguration: AppConfiguration) {

    }

    ngOnInit() {
        this.loading = true;
    }

    loadListLazy(event: LazyLoadEvent) {

        let pageIndex = event.first / event.rows + 1;

        this.subscription = this.accountManagerService.getUsers(pageIndex, event.rows).subscribe(results =>
        {
            this.userList = results;
            console.log(results);
            this.loading = false;
        }
            , error => {
                this.loading = false;
                this.errorMessage = <any>error;
                this.msgs = [];
                this.msgs.push({ severity: 'error', summary: 'User-list:', detail: this.errorMessage });
            });

    }

    Delete(id: any): void {
        console.log(id);
        this.subscription = this.accountManagerService.DeleteUser(id).subscribe(results => {
            this.msgs = [];
            this.msgs.push({ severity: 'success', summary: 'Users:', detail: 'User has been deleted' });
        }
            , error => {

                this.errorMessage = <any>error;
                this.msgs = [];
                this.msgs.push({ severity: 'error', summary: 'User-list:', detail: this.errorMessage });
            });
    }

    unblockUser(id: any): void {
        console.log(id);
        this.subscription = this.accountManagerService.unblockUser(id).subscribe(results => {
            this.msgs = [];
            this.msgs.push({ severity: 'success', summary: 'Users:', detail: 'User has been unblock' });
        }
            , error => {

                this.errorMessage = <any>error;
                this.msgs = [];
                this.msgs.push({ severity: 'error', summary: 'User-list:', detail: this.errorMessage });
            });
    }

    blockUser(id: any): void {
        console.log(id);
        this.subscription = this.accountManagerService.blockUser(id).subscribe(results => {
            this.msgs = [];
            this.msgs.push({ severity: 'success', summary: 'Users:', detail: 'User has been block' });
        }
            , error => {
                this.errorMessage = <any>error;
                this.msgs = [];
                this.msgs.push({ severity: 'error', summary: 'User-list:', detail: this.errorMessage });
            });
    }

    goBack(): void {
        this.location.back();
    }

    ngOnDestroy()
    {
        this.subscription.unsubscribe();
        //this.ngUnsubscribe.next();
        // Now let's also unsubscribe from the subject itself:
        //this.ngUnsubscribe.unsubscribe();

    }
}

//https://github.com/mbrdar/angular-unsubscribe/blob/master/src/app/unsubscribe-card/unsubscribe-card.component.ts


//import { Role } from '../../models/user-models/role.model';
//import { Permission } from '../../models/user-models/permission.model';
//import { UserEdit } from '../../models/user-models/user-edit.model';

//import { UserInfoComponent } from "./user-info.component";
//import { Utilities } from "../../services/utilities";
//setTimeout(() => {
//}, 1000);
 //this.loading = true;

//}
        //else {
        //    //this.accountManagementService.getUsers().subscribe(users => this.onDataLoadSuccessful(users, this.accountManagementService.currentUser.roles.map(x => new Role(x))), error => this.onDataLoadFailed(error));
        //}
        //let canViewRoles = true;
        //if (canViewRoles) {
//onDataLoadSuccessful(users: IUserInfoModel[], roles: Role[]) {
    //    //this.alertService.stopLoadingMessage();
    //    //this.loadingIndicator = false;
    //    console.log(users);
    //    console.log(roles);
    //    users.forEach((user, index, users) => {
    //        (<any>user).index = index + 1;
    //    });

    //    this.rowsCache = [...users];
    //    this.rows = users;

    //    this.allRoles = roles;
    //}

//onDataLoadFailed(error: any) {
//    //this.alertService.stopLoadingMessage();
//    //this.loadingIndicator = false;
//    console.log(error);
//    //this.alertService.showStickyMessage("Load Error", `Unable to retrieve users from the server.\r\nErrors: "${Utilities.getHttpResponseMessage(error)}"`,
//    //    MessageSeverity.error, error);
//}


// this.msgs = [];
        //this.msgs.push({ severity: 'success', summary: 'Courts:', detail: 'Your data has been successfully deleted' });

        //this.alertService.startLoadingMessage();
        //this.loadingIndicator = true;