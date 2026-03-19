import type { DataProvider } from "@refinedev/core";
import { axiosInstance } from "./axiosInstance";

export const dataProvider: DataProvider = {
  getList: async ({ resource, pagination, sorters, filters }) => {
    const params: Record<string, any> = {};

    if (pagination) {
      const pg = pagination as Record<string, unknown>;
      params.page = pg["current"] ?? pg["page"] ?? 1;
      params.pageSize = pg["pageSize"] ?? 20;
    }

    if (sorters && sorters.length > 0) {
      params.sort = sorters.map((s) => `${s.field}:${s.order}`).join(",");
    }

    if (filters && filters.length > 0) {
      filters.forEach((filter) => {
        if ("field" in filter) {
          params[`filter.${filter.field}`] = filter.value;
        }
      });
    }

    const { data } = await axiosInstance.get(`/${resource}`, { params });

    return {
      data: data.items ?? data,
      total: data.total ?? (data.items ? data.total : data.length),
    };
  },

  getOne: async ({ resource, id }) => {
    const { data } = await axiosInstance.get(`/${resource}/${id}`);
    return { data };
  },

  create: async ({ resource, variables }) => {
    const { data } = await axiosInstance.post(`/${resource}`, variables);
    return { data };
  },

  update: async ({ resource, id, variables }) => {
    const { data } = await axiosInstance.put(`/${resource}/${id}`, variables);
    return { data };
  },

  deleteOne: async ({ resource, id }) => {
    const { data } = await axiosInstance.delete(`/${resource}/${id}`);
    return { data };
  },

  getApiUrl: () => axiosInstance.defaults.baseURL ?? "",
};
