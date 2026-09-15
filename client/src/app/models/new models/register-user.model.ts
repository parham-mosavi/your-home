export interface RegisterUser {
    userName: string;
    firstName: string;
    lastName: string;
    phoneNumber: string;
    job?: string | null;
    password: string;
    confirmPassword: string; 
}