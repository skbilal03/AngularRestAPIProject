import { Component,OnInit } from '@angular/core';
import {FormGroup,FormControl,Validators,FormBuilder } from '@angular/forms';
import { Router } from '@angular/router';
import { NgToastService } from 'ng-angular-popup';
import ValidateForm from 'src/app/helpers/validateform';
import { AuthService } from 'src/app/services/auth.service';
import { UserStoreService } from 'src/app/services/user-store.service';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html'
  //styleUrls: ['./login.component.css']
})
export class LoginComponent implements OnInit {

  type:string="password";
  isText:boolean=false;
  eyeIcon:string="fa-eye-slash";
  public loginForm:FormGroup;

  constructor(private auth:AuthService,private router:Router,private toast:NgToastService,private userStore:UserStoreService) {

    var _builder=new FormBuilder();
    this.loginForm=_builder.group({});
 }


 ngOnInit(): void {

   this.loginForm.addControl("username",new FormControl('',Validators.required));
   this.loginForm.addControl("password",new FormControl('',Validators.required));

 }

  hideShowPass(){
    this.isText=!this.isText;
    this.isText ? this.eyeIcon="fa-eye": this.eyeIcon="fa-eye-slash";
    this.isText ? this.type="text": this.type="password";
  }

  onLogin(){

    if(this.loginForm.valid){

      console.log(this.loginForm.value);

      this.auth.login(this.loginForm.value)
      .subscribe({
        next:(res)=>{
          //alert(res.message);
          this.loginForm.reset();
          this.auth.storeToken(res.accessToken);
          this.auth.storeRefreshToken(res.refreshToken);
          const tokenPayload=this.auth.decodedToken();
          this.userStore.setFullNameFromStore(tokenPayload.unique_name);
          this.userStore.setRoleFromStore(tokenPayload.role);
          console.log(res.token);
          this.toast.success({detail:"Success",summary:res.message,duration:5000});
          this.router.navigate(['dashboard']);

        },
        error:(err)=>{
          //alert(err?.error.message)
          this.toast.error({detail:"Error",summary:"Something when Wrong!",duration:5000});
        }
   })

    }
    else{
      //console.log("Form is not valid");
      ValidateForm.validateAllFormFields(this.loginForm);
      alert("Form is not valid");
    }

  }
  
}
