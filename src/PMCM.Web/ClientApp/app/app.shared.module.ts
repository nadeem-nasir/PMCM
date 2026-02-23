import { NgModule, ErrorHandler } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpModule } from '@angular/http';
import { RouterModule } from '@angular/router';


import { HttpClientModule } from '@angular/common/http';

/* Account login , registration, social logins*/
import { CoreModule } from '../app/core/core.module';//'@app/core';
import { HomeModule } from './home/home.module';
import { routing } from './app.routes';
//import { AppService } from './app.service';



import { NavLeftMenuComponent } from './components/navmenu/navleftmenu.component';
import { NavHeaderMenuComponent } from './components/navmenu/navheader.component';

import { AppComponent } from './components/app/app.component';

import { HomeComponent } from './components/home/home.component';
import { FetchDataComponent } from './components/fetchdata/fetchdata.component';
import { CounterComponent } from './components/counter/counter.component';

@NgModule({
    declarations: [
        AppComponent,
        NavLeftMenuComponent,
        NavHeaderMenuComponent,
        CounterComponent,
        FetchDataComponent,
        HomeComponent
    ],
    imports: [
        CommonModule,
        HttpModule,
        HttpClientModule,
        FormsModule,
        routing,
        CoreModule.forRoot(),
        HomeModule,
        RouterModule.forRoot([
            { path: '', redirectTo: 'home', pathMatch: 'full' },
            { path: 'home', component: HomeComponent },
            { path: 'counter', component: CounterComponent },
            { path: 'fetch-data', component: FetchDataComponent },
            { path: '**', redirectTo: 'home' }
        ])
    ],
    providers: [
        //{ provide: 'BASE_URL', useFactory: getBaseUrl },
        //{ provide: ErrorHandler, useClass: AppErrorHandler }, 
        //AppService
        
    ],

    exports: [
        //StarComponent,
        //CommonModule,
        //SharedModule
    ]
})
export class AppModuleShared {
}

export function getBaseUrl() {
    return document.getElementsByTagName('base')[0].href;
}