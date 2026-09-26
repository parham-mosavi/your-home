import { Routes } from '@angular/router';
import { HomeComponent } from './components/home/home.component';
import { FooterComponent } from './components/footer/footer.component';
import { NavbarComponent } from './components/navbar/navbar.component';
import { NotfoundComponent } from './components/notfound/notfound.component';
import { ShopComponent } from './components/shop/shop.component';
import { TechomeComponent } from './components/techome/techome.component';
import { BuihomeComponent } from './components/buihome/buihome.component';
import { DorehiComponent } from './components/dorehi/dorehi.component';
import { authLoggedInGuard } from './guards/auth-logged-in.guard';
import { authGuard } from './guards/auth.guard';
import { MemberDetailsComponent } from './components/members/member-details/member-details.component';
import { MemberCardComponent } from './components/members/member-card/member-card.component';
import { MemberListComponent } from './components/members/member-list/member-list.component';
import { RegisterComponent } from './components/accunt/register/register.component';
import { LoginComponent } from './components/accunt/login/login.component';

export const routes: Routes = [
    { path: '', component: HomeComponent },
    // { path: 'home', component: HomeComponent },
    // { path: 'members/member-card', component: MemberCardComponent },
    { path: 'account/register', component: RegisterComponent, canActivate: [authLoggedInGuard] },
    { path: 'account/login', component: LoginComponent, canActivate: [authLoggedInGuard] },
    { path: 'footer', component: FooterComponent },
    { path: 'navbar', component: NavbarComponent },
    // { path: 'members/member', component: MembersComponent },
    { path: 'dorahi', component: DorehiComponent },
    { path: 'shop', component: ShopComponent },
    { path: 'member-card', component: MemberListComponent},
    { path: 'member-list', component: MemberCardComponent, canActivate: [authGuard] },
    { path: 'member-details', component: MemberDetailsComponent, canActivate: [authGuard] },
    { path: 'homebui', component: BuihomeComponent, canActivate: [authGuard] },
    { path: 'hometec', component: TechomeComponent, canActivate: [authGuard] },
    { path: '**', component: NotfoundComponent },
];
