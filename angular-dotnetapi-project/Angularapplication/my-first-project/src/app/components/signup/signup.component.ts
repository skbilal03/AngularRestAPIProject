import { Component,OnInit } from '@angular/core';
import { FormGroup,FormControl,Validators,FormBuilder } from '@angular/forms';
import { Router } from '@angular/router';
import { NgToastService } from 'ng-angular-popup';
import ValidateForm from 'src/app/helpers/validateform';
import { AuthService } from 'src/app/services/auth.service';

@Component({
  selector: 'app-signup',
  templateUrl: './signup.component.html'
  //styleUrls: ['./signup.component.css']
})
export class SignupComponent implements OnInit {

  type:string="password";
  isText:boolean=false;
  eyeIcon:string="fa-eye-slash";
  public signupForm:FormGroup;

  constructor(private auth:AuthService,private router:Router,private toast:NgToastService){

    var _builder=new FormBuilder();
    this.signupForm=_builder.group({});

   }

  ngOnInit(): void {
    
    this.signupForm.addControl("firstName",new FormControl('',Validators.required));
    this.signupForm.addControl("lastName",new FormControl('',Validators.required));
    this.signupForm.addControl("email",new FormControl('',Validators.required));

    this.signupForm.addControl("username",new FormControl('',Validators.required));
   this.signupForm.addControl("password",new FormControl('',Validators.required));

  }

  hideShowPass(){
    this.isText=!this.isText;
    this.isText ? this.eyeIcon="fa-eye": this.eyeIcon="fa-eye-slash";
    this.isText ? this.type="text": this.type="password";

  }

  onSignup(){

    if(this.signupForm.valid){

      this.auth.signUp(this.signupForm.value)
      .subscribe({
        next:(res=>{
          //alert(res.message);
          this.toast.success({detail:"Success",summary:res.message,duration:5000});
          this.signupForm.reset();
          this.router.navigate(['login']);
        }),
        error:(err=>{
          //alert(err?.error.message)
          this.toast.error({detail:"Error",summary:err?.error.message,duration:5000});
        })
   })
      //console.log(this.signupForm.value);

    }
    else{
      //console.log("Form is not valid");
      ValidateForm.validateAllFormFields(this.signupForm);
      alert("Form is not valid");
    }

  }

}
