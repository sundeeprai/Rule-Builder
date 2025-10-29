/* eslint-disable */
/* tslint:disable */
// @ts-nocheck
/*
 * ---------------------------------------------------------------
 * ## THIS FILE WAS GENERATED VIA SWAGGER-TYPESCRIPT-API        ##
 * ##                                                           ##
 * ## AUTHOR: acacode                                           ##
 * ## SOURCE: https://github.com/acacode/swagger-typescript-api ##
 * ---------------------------------------------------------------
 */

/** Types of update operations supported */
export enum UpdateOperationType {
  Prefix = "prefix",
  Suffix = "suffix",
  Assign = "assign",
  Concatenate = "concatenate",
  SetValue = "setValue",
}

export interface ApplyRuleRequest {
  /** @format int32 */
  ruleId?: number;
}

export interface CreateRuleRequest {
  /** @format int32 */
  id?: number;
  name?: string | null;
  description?: string | null;
  ruleJson?: string | null;
  updates?: UpdateOperation[] | null;
  type?: string | null;
  isActive?: boolean;
}

export interface Rule {
  /** @format int32 */
  id?: number;
  name?: string | null;
  description?: string | null;
  ruleJson?: string | null;
  type?: string | null;
  isActive?: boolean;
  /** @format date-time */
  createAt?: string;
  /** @format date-time */
  updateAt?: string | null;
}

export interface RuleBuilderField {
  name: string | null;
  label: string | null;
  inputType: string | null;
  operators?: RuleBuilderOperator[] | null;
}

export interface RuleBuilderOperator {
  name: string | null;
  label: string | null;
}

export interface Transaction {
  /** @format int64 */
  id?: number;
  market?: string | null;
  transactionType?: string | null;
  /** @format date-time */
  transactionDate?: string;
  reference1?: string | null;
  reference2?: string | null;
  reference3?: string | null;
  reference4?: string | null;
  reference5?: string | null;
  /** @format date-time */
  createAt?: string;
  /** @format date-time */
  updateAt?: string | null;
  transactionLines?: TransactionLine[] | null;
}

export interface TransactionLine {
  /** @format int64 */
  id?: number;
  /** @format int64 */
  transactionId?: number;
  account?: string | null;
  reference1?: string | null;
  reference2?: string | null;
  reference3?: string | null;
  reference4?: string | null;
  reference5?: string | null;
  /** @format date-time */
  createAt?: string;
  /** @format date-time */
  updateAt?: string | null;
  transaction?: Transaction;
}

/** Represents a single update operation to be applied to an entity */
export interface UpdateOperation {
  /** The target field path (e.g., "Transaction.Reference4", "TransactionLines[*].Reference4") */
  target?: string | null;
  /** Types of update operations supported */
  operation?: UpdateOperationType;
  /**
   * Source field path(s) for the operation
   * Used by: Prefix, Suffix, Assign, Concatenate operations
   */
  sources?: string[] | null;
  /**
   * Value for the operation. Usage depends on operation type:
   * - Prefix: The prefix text to add (e.g., "SE")
   * - Suffix: The suffix text to add (e.g., "_COMPLETE")
   * - SetValue: The static value to assign (e.g., "PROCESSED")
   * - Concatenate: The separator between values (e.g., "-")
   */
  value?: string | null;
}

export interface UpdateRule {
  /** @format int32 */
  id?: number;
  name?: string | null;
  description?: string | null;
  ruleJson?: string | null;
  type?: string | null;
  isActive?: boolean;
  /** @format date-time */
  createAt?: string;
  /** @format date-time */
  updateAt?: string | null;
  updateJson?: string | null;
}

import type {
  AxiosInstance,
  AxiosRequestConfig,
  HeadersDefaults,
  ResponseType,
} from "axios";
import axios from "axios";

export type QueryParamsType = Record<string | number, any>;

export interface FullRequestParams
  extends Omit<AxiosRequestConfig, "data" | "params" | "url" | "responseType"> {
  /** set parameter to `true` for call `securityWorker` for this request */
  secure?: boolean;
  /** request path */
  path: string;
  /** content type of request body */
  type?: ContentType;
  /** query params */
  query?: QueryParamsType;
  /** format of response (i.e. response.json() -> format: "json") */
  format?: ResponseType;
  /** request body */
  body?: unknown;
}

export type RequestParams = Omit<
  FullRequestParams,
  "body" | "method" | "query" | "path"
>;

export interface ApiConfig<SecurityDataType = unknown>
  extends Omit<AxiosRequestConfig, "data" | "cancelToken"> {
  securityWorker?: (
    securityData: SecurityDataType | null,
  ) => Promise<AxiosRequestConfig | void> | AxiosRequestConfig | void;
  secure?: boolean;
  format?: ResponseType;
}

export enum ContentType {
  Json = "application/json",
  JsonApi = "application/vnd.api+json",
  FormData = "multipart/form-data",
  UrlEncoded = "application/x-www-form-urlencoded",
  Text = "text/plain",
}

export class HttpClient<SecurityDataType = unknown> {
  public instance: AxiosInstance;
  private securityData: SecurityDataType | null = null;
  private securityWorker?: ApiConfig<SecurityDataType>["securityWorker"];
  private secure?: boolean;
  private format?: ResponseType;

  constructor({
    securityWorker,
    secure,
    format,
    ...axiosConfig
  }: ApiConfig<SecurityDataType> = {}) {
    this.instance = axios.create({
      ...axiosConfig,
      baseURL: axiosConfig.baseURL || "",
    });
    this.secure = secure;
    this.format = format;
    this.securityWorker = securityWorker;
  }

  public setSecurityData = (data: SecurityDataType | null) => {
    this.securityData = data;
  };

  protected mergeRequestParams(
    params1: AxiosRequestConfig,
    params2?: AxiosRequestConfig,
  ): AxiosRequestConfig {
    const method = params1.method || (params2 && params2.method);

    return {
      ...this.instance.defaults,
      ...params1,
      ...(params2 || {}),
      headers: {
        ...((method &&
          this.instance.defaults.headers[
            method.toLowerCase() as keyof HeadersDefaults
          ]) ||
          {}),
        ...(params1.headers || {}),
        ...((params2 && params2.headers) || {}),
      },
    };
  }

  protected stringifyFormItem(formItem: unknown) {
    if (typeof formItem === "object" && formItem !== null) {
      return JSON.stringify(formItem);
    } else {
      return `${formItem}`;
    }
  }

  protected createFormData(input: Record<string, unknown>): FormData {
    if (input instanceof FormData) {
      return input;
    }
    return Object.keys(input || {}).reduce((formData, key) => {
      const property = input[key];
      const propertyContent: any[] =
        property instanceof Array ? property : [property];

      for (const formItem of propertyContent) {
        const isFileType = formItem instanceof Blob || formItem instanceof File;
        formData.append(
          key,
          isFileType ? formItem : this.stringifyFormItem(formItem),
        );
      }

      return formData;
    }, new FormData());
  }

  public request = async <T = any, _E = any>({
    secure,
    path,
    type,
    query,
    format,
    body,
    ...params
  }: FullRequestParams): Promise<T> => {
    const secureParams =
      ((typeof secure === "boolean" ? secure : this.secure) &&
        this.securityWorker &&
        (await this.securityWorker(this.securityData))) ||
      {};
    const requestParams = this.mergeRequestParams(params, secureParams);
    const responseFormat = format || this.format || undefined;

    if (
      type === ContentType.FormData &&
      body &&
      body !== null &&
      typeof body === "object"
    ) {
      body = this.createFormData(body as Record<string, unknown>);
    }

    if (
      type === ContentType.Text &&
      body &&
      body !== null &&
      typeof body !== "string"
    ) {
      body = JSON.stringify(body);
    }

    return this.instance
      .request({
        ...requestParams,
        headers: {
          ...(requestParams.headers || {}),
          ...(type ? { "Content-Type": type } : {}),
        },
        params: query,
        responseType: responseFormat,
        data: body,
        url: path,
      })
      .then((response) => response.data);
  };
}

/**
 * @title RuleBuilder.API
 * @version 1.0
 */
export class Api<
  SecurityDataType extends unknown,
> extends HttpClient<SecurityDataType> {
  api = {
    /**
     * No description
     *
     * @tags Rules
     * @name RulesList
     * @request GET:/api/Rules
     */
    rulesList: (params: RequestParams = {}) =>
      this.request<UpdateRule[], any>({
        path: `/api/Rules`,
        method: "GET",
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Rules
     * @name RulesCreate
     * @request POST:/api/Rules
     */
    rulesCreate: (data: CreateRuleRequest, params: RequestParams = {}) =>
      this.request<Rule, any>({
        path: `/api/Rules`,
        method: "POST",
        body: data,
        type: ContentType.Json,
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Rules
     * @name RulesDetail
     * @request GET:/api/Rules/{id}
     */
    rulesDetail: (id: number, params: RequestParams = {}) =>
      this.request<UpdateRule, any>({
        path: `/api/Rules/${id}`,
        method: "GET",
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Rules
     * @name RulesUpdate
     * @request PUT:/api/Rules/{id}
     */
    rulesUpdate: (
      id: number,
      data: CreateRuleRequest,
      params: RequestParams = {},
    ) =>
      this.request<UpdateRule, any>({
        path: `/api/Rules/${id}`,
        method: "PUT",
        body: data,
        type: ContentType.Json,
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Rules
     * @name RulesDelete
     * @request DELETE:/api/Rules/{id}
     */
    rulesDelete: (id: number, params: RequestParams = {}) =>
      this.request<void, any>({
        path: `/api/Rules/${id}`,
        method: "DELETE",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Rules
     * @name RulesGetFieldsList
     * @request GET:/api/Rules/get-fields
     */
    rulesGetFieldsList: (params: RequestParams = {}) =>
      this.request<RuleBuilderField[], any>({
        path: `/api/Rules/get-fields`,
        method: "GET",
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Rules
     * @name RulesApplyRuleCreate
     * @request POST:/api/Rules/ApplyRule
     */
    rulesApplyRuleCreate: (
      data: ApplyRuleRequest,
      params: RequestParams = {},
    ) =>
      this.request<void, any>({
        path: `/api/Rules/ApplyRule`,
        method: "POST",
        body: data,
        type: ContentType.Json,
        ...params,
      }),

    /**
     * No description
     *
     * @tags Rules
     * @name RulesResetTransactionsCreate
     * @request POST:/api/Rules/ResetTransactions
     */
    rulesResetTransactionsCreate: (params: RequestParams = {}) =>
      this.request<void, any>({
        path: `/api/Rules/ResetTransactions`,
        method: "POST",
        ...params,
      }),

    /**
     * No description
     *
     * @tags TransactionLines
     * @name TransactionLinesList
     * @request GET:/api/TransactionLines
     */
    transactionLinesList: (params: RequestParams = {}) =>
      this.request<TransactionLine[], any>({
        path: `/api/TransactionLines`,
        method: "GET",
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags TransactionLines
     * @name TransactionLinesCreate
     * @request POST:/api/TransactionLines
     */
    transactionLinesCreate: (
      data: TransactionLine,
      params: RequestParams = {},
    ) =>
      this.request<TransactionLine, any>({
        path: `/api/TransactionLines`,
        method: "POST",
        body: data,
        type: ContentType.Json,
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags TransactionLines
     * @name TransactionLinesDetail
     * @request GET:/api/TransactionLines/{id}
     */
    transactionLinesDetail: (id: number, params: RequestParams = {}) =>
      this.request<TransactionLine, any>({
        path: `/api/TransactionLines/${id}`,
        method: "GET",
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags TransactionLines
     * @name TransactionLinesDelete
     * @request DELETE:/api/TransactionLines/{id}
     */
    transactionLinesDelete: (id: number, params: RequestParams = {}) =>
      this.request<void, any>({
        path: `/api/TransactionLines/${id}`,
        method: "DELETE",
        ...params,
      }),

    /**
     * No description
     *
     * @tags TransactionLines
     * @name TransactionLinesByTransactionDetail
     * @request GET:/api/TransactionLines/by-transaction/{transactionId}
     */
    transactionLinesByTransactionDetail: (
      transactionId: number,
      params: RequestParams = {},
    ) =>
      this.request<TransactionLine[], any>({
        path: `/api/TransactionLines/by-transaction/${transactionId}`,
        method: "GET",
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Transactions
     * @name TransactionsList
     * @request GET:/api/Transactions
     */
    transactionsList: (params: RequestParams = {}) =>
      this.request<Transaction[], any>({
        path: `/api/Transactions`,
        method: "GET",
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Transactions
     * @name TransactionsCreate
     * @request POST:/api/Transactions
     */
    transactionsCreate: (data: Transaction, params: RequestParams = {}) =>
      this.request<Transaction, any>({
        path: `/api/Transactions`,
        method: "POST",
        body: data,
        type: ContentType.Json,
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Transactions
     * @name TransactionsDetail
     * @request GET:/api/Transactions/{id}
     */
    transactionsDetail: (id: number, params: RequestParams = {}) =>
      this.request<Transaction, any>({
        path: `/api/Transactions/${id}`,
        method: "GET",
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Transactions
     * @name TransactionsDelete
     * @request DELETE:/api/Transactions/{id}
     */
    transactionsDelete: (id: number, params: RequestParams = {}) =>
      this.request<void, any>({
        path: `/api/Transactions/${id}`,
        method: "DELETE",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Transactions
     * @name TransactionsWithLinesList
     * @request GET:/api/Transactions/{id}/with-lines
     */
    transactionsWithLinesList: (id: number, params: RequestParams = {}) =>
      this.request<Transaction, any>({
        path: `/api/Transactions/${id}/with-lines`,
        method: "GET",
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Transactions
     * @name TransactionsByMarketDetail
     * @request GET:/api/Transactions/by-market/{market}
     */
    transactionsByMarketDetail: (market: string, params: RequestParams = {}) =>
      this.request<Transaction[], any>({
        path: `/api/Transactions/by-market/${market}`,
        method: "GET",
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Transactions
     * @name TransactionsByTypeDetail
     * @request GET:/api/Transactions/by-type/{transactionType}
     */
    transactionsByTypeDetail: (
      transactionType: string,
      params: RequestParams = {},
    ) =>
      this.request<Transaction[], any>({
        path: `/api/Transactions/by-type/${transactionType}`,
        method: "GET",
        format: "json",
        ...params,
      }),
  };
}
