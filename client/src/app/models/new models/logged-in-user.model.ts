export interface LoggedInUser {
firstName: any;
    phoneNumber: string;
    userName: string; 
    job: string;
    token: string;
    profilePhotoUrl: string | undefined;
    roles: string[];
}