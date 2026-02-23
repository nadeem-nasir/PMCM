import { NgModule } from '@angular/core';

import { SharedModule } from '@app/shared';

import { UsersListComponent } from './users-list/users-list.component';
import { UsersInviteComponent } from './users-invite/users-invite.component';
import { routing } from './users-management.routes';

//primeng 
//import { DataViewModule } from 'primeng/dataview';
import { TableModule } from 'primeng/table';
import { MessagesModule } from 'primeng/components/messages/messages';
//import { ChipsModule } from 'primeng/chips';
//end primeng
//import { AccountManagementService } from '../services/account.service';
////import { AppErrorHandler } from '../services/app-error.handler';
//import { ConfigurationService } from '../services/configuration.service';
//import { LocalStoreManager } from '../services/local-store-manager.service';
//import { EndpointFactory } from '../services/endpoint-factory.service';
//import { AccountEndpoint } from '../services/account-endpoint.service';


@NgModule({  
    declarations: [UsersListComponent, UsersInviteComponent],
    imports: [
        routing,
        SharedModule,
        //DataViewModule,
        TableModule,
        MessagesModule,
       
    ],
    providers: [
        //AccountManagementService,     
        //ConfigurationService,
        //AccountEndpoint,
        //LocalStoreManager,
        //EndpointFactory
    ]
})
export class UsersManagementModule { }
