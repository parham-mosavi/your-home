export interface LoggedInUser {
    phoneNumber: string;
    userName: string; 
    job: string;
    token: string;
    profilePhotoUrl: string | undefined;
    roles: string[];
}