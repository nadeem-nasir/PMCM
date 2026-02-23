import { Routes, RouterModule } from '@angular/router';

import { UsersListComponent} from './users-list/users-list.component';
import { UsersInviteComponent } from './users-invite/users-invite.component';

const routes: Routes = [
    { path: '', component: UsersListComponent, data: { state: 'users-list' } }, 
    { path: 'users-invite', component: UsersInviteComponent }
];

export const routing = RouterModule.forChild(routes);
