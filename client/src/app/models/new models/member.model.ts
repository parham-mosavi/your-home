import { Photo } from "./photos.model";

export interface Member{
    userName: string;
    firstName: string;
    lastName: string;
    phoneNumber: string;
    city: string;
    country: string;
    address: string;
    postCode: string;
    floor: number;
    Unit: number;
    job: string;
    lastActive: string;
    photos: Photo[];
}