import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { NgToastService } from 'ng-angular-popup';
import { AuthService } from '../services/auth.service';


export const authenticationGuard: CanActivateFn = (route, state) => {

  var auth=inject(AuthService);
  var toast=inject(NgToastService);
  var _router=inject(Router);

   if(auth.isLoggedIn()){
      return true;
   }
  else{
      toast.error({detail:"Error",summary:"Please Login First!"});
      _router.navigate(['login']);
    return false;
  }
  

};
