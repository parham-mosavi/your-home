export interface LoggedInUser {
    firstName: any;
    userName: string;
    phoneNumber: string;
    lastName: string;
    job: string;
    token: string;
    profilePhotoUrl: string | undefined;
    roles: string[];
}