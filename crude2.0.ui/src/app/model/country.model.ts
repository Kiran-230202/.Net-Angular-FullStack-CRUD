export class Country {
    public id : number = 0;
    public name ?: string;
}

export class State{
    public id : number = 0;
    public name ?: string;
    public countryId ?: number;
}

export class City{
    public id : number = 0;
    public name ?: string;
    public stateId ?: number;
}