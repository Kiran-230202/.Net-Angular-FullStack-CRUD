import { City, Country, State } from "./country.model";

export class CitizenMainModel {
    id: number = 0;
    firstName?: string;
    lastName?: string;
    email?: string;
}

export class CitizenModel extends CitizenMainModel {
    countryId: number = 0;
    countryName?: string;
    stateId: number = 0;
    stateName?: string;
    cityId: number = 0;
    cityName?: string;
    gender?: boolean;
    genderValue?: string;
    phone?: string;
    dob?: string;
    postalCode?: string;
}

export class CitizenGridModel {
    citizens?: CitizenModel[];
}

export class CitizenListModel {
    countries?: Country[];
    states?: State[];
    cities?: City[];
}