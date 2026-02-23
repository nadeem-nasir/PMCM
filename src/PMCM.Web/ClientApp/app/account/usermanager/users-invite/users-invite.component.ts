import { Component, OnInit, AfterViewInit, TemplateRef, ViewChild, Input, OnDestroy } from '@angular/core';
import { HttpClient, HttpResponse, HttpParams } from '@angular/common/http';
import { FormGroup, ReactiveFormsModule, FormBuilder, Validators, AbstractControl, ValidatorFn, FormArray } from "@angular/forms";
import { Router } from '@angular/router';
import { Subscription } from 'rxjs/Subscription';
import { AccountManagerService } from '@app/services';
import { AppConfiguration } from "../../../app.config";
import { IUserInfoModel, IUserInfoPageModel, IUserInviteModel } from '../../../shared/models/user.model';
import { Message } from 'primeng/components/common/api';
import { Location } from '@angular/common';
import { LazyLoadEvent } from 'primeng/components/common/lazyloadevent';

@Component({
    selector: 'users-invite',
    templateUrl: './users-invite.component.html',

})
export class UsersInviteComponent implements OnInit, OnDestroy {

    fgForm: FormGroup;
    msgs: Message[] = [];
    errorMessage: string = "";
    subscription: Subscription;
    
    constructor
        (
        private location: Location,
        private router: Router,
        public fb: FormBuilder,
        private accountManagerService: AccountManagerService)
    {

    }
    ngOnInit() {
        this.fgForm = this.fb.group({
            emails: ['', [Validators.required, Validators.minLength(3)]],
        });
    }

    save(): void {     
        var formValue = this.fgForm.value;

        if (formValue.emails)
        {
            let emailIdsArr: any[] = formValue.emails.split(/,|;/g);            
            var duplicates = emailIdsArr.reduce(function (acc, el, i, arr) {
                if (arr.indexOf(el) !== i && acc.indexOf(el) < 0) acc.push(el); return acc;
            }, []);

            if (duplicates && duplicates.length > 0)
            {              
                this.fgForm.controls['emails'].setErrors({ 'duplicateemail': true });
                this.fgForm.controls['emails'].markAsTouched();
                return;
            }
            
            for (let emailItem of emailIdsArr)
            {
                if (typeof emailItem != 'undefined' && emailItem && !this.validateSingleEmail(emailItem))
                {
                    this.fgForm.controls['emails'].setErrors({ 'incorrect': true });
                    this.fgForm.controls['emails'].markAsTouched();
                    return;
                }
            }    

            var model: IUserInviteModel = {emails:[]};
            for (let emailItem of emailIdsArr)
            {
                model.emails.push(emailItem);
            }
            //save
            //var model = formValue as IUserInviteModel;
            console.log(model);
            this.accountManagerService.InviteUsers(model).subscribe(results => {
                this.msgs = [];
                this.msgs.push({ severity: 'success', summary: 'Users:', detail: 'User has been invited' });
            }
                , error => {

                    this.errorMessage = <any>error;
                    this.msgs = [];
                    this.msgs.push({ severity: 'error', summary: 'Users:', detail: this.errorMessage });
                });
        }
    }

    goBack(): void {
        this.location.back();
    }

    ngOnDestroy() {

        if (this.subscription) {
            this.subscription.unsubscribe();
        }
        //this.ngUnsubscribe.next();
        // Now let's also unsubscribe from the subject itself:
        //this.ngUnsubscribe.unsubscribe();
    }

    cancel() {
        this.router.navigate(['home']);
    }

    
    validateSingleEmail(email) {
        var re = /^[\W]*([\w+\-.%]+@[\w\-.]+\.[A-Za-z]{2,4}[\W]*,{1}[\W]*)*([\w+\-.%]+@[\w\-.]+\.[A-Za-z]{2,4})[\W]*$/;        
        return re.test(String(email.trim()).toLowerCase());
    }

    /* 
    //https://stackoverflow.com/questions/13142635/how-can-i-create-an-object-based-on-an-interface-file-definition-in-typescript
    */



    //findDuplicate(arra1)
    //{
    //    var i,
    //        len = arra1.length,
    //        result = [],
    //        obj = {};
    //    for (i = 0; i < len; i++) {
    //        obj[arra1[i]] = 0;
    //    }
    //    for (i in obj) {
    //        result.push(i);
    //    }
    //    return result;
    //}
}

///^(([^<>()\[\]\\.,;:\s@"]+(\.[^<>()\[\]\\.,;:\s@"]+)*)|(".+"))@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\])|(([a-zA-Z\-0-9]+\.)+[a-zA-Z]{2,}))$/;
//validateEmail(event)
    //{
    //    console.log(event.value);
    //    this.errorMessage = ''; // reinitialize error message
    //    this.msgs = [];        
    //    if (!this.validateEmail(event.value))
    //    {
    //        this.msgs.push({ severity: 'error', summary: 'User-list:', detail: event.value + ' is not a valid mail address !' });           
    //    }
    //}
