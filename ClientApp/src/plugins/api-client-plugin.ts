import {recruitmentApi, type RecruitmentApi} from '@/api/recruitment-api.ts';

/**
 * Access to the Api. Use this in a Pinia store, not directly in a component.
 */
export function useRecruitmentApi(): RecruitmentApi {
    return recruitmentApi;
}
