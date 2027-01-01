export interface RegisterUser {
    phoneNumber: string;
    job?: string | null;
    password: string;
    confirmPassword: string; 
}