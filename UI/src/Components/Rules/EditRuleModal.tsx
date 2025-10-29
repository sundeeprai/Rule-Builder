import React, { useMemo, useState, useEffect } from 'react';
import Modal from 'react-modal';
import { QueryBuilder, RuleGroupType, Field } from 'react-querybuilder';
import 'react-querybuilder/dist/query-builder.css';
import { RuleBuilderField, useRuleFields } from './queries/RuleQueuries';
import { UpdateOperation, UpdateOperationType, UpdateRule } from '../../api/api';
import { RuleFormData } from './AddRuleModal';

interface EditRuleModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (id: number, ruleData: RuleFormData) => void;
  rule: UpdateRule | null;
}

const initialQuery: RuleGroupType = {
  combinator: 'and',
  rules: []
};

const EditRuleModal: React.FC<EditRuleModalProps> = ({ isOpen, onClose, onSubmit, rule }) => {
  const [formData, setFormData] = useState({
    name: '',
    description: '',
    isActive: true,
  });
  const [query, setQuery] = useState<RuleGroupType>(initialQuery);
  const [updateOperations, setUpdateOperations] = useState<UpdateOperation[]>([]);


  const { data: ruleBuilderFields = [], isLoading, error } = useRuleFields();


  const mapJsonLogicToQueryBuilder = (jsonLogicOp: string): string => {
    const reverseMap: { [key: string]: string } = {
      '==': '=',
      '!=': '!=',
      '<': '<',
      '<=': '<=',
      '>': '>',
      '>=': '>=',
      'in': 'in',
      'startsWith': 'beginsWith',
      'endsWith': 'endsWith',
      '!in': 'notIn'
    };
    return reverseMap[jsonLogicOp] || jsonLogicOp;
  };


  const convertJsonLogicToQueryBuilder = (jsonLogic: any): RuleGroupType => {
    const parseRule = (logic: any, parentCollection?: string): any => {
      if (!logic || typeof logic !== 'object') {
        return null;
      }

      const keys = Object.keys(logic);
      if (keys.length === 0) {
        return null;
      }

      const operator = keys[0];


      if (operator === 'and' || operator === 'or') {
        const rules = logic[operator];
        if (!Array.isArray(rules)) {
          return null;
        }

        const parsedRules = rules.map((rule: any) => parseRule(rule, parentCollection)).filter(Boolean);

        return {
          combinator: operator,
          rules: parsedRules,
          not: false
        };
      }


      if (operator === 'some') {
        const [varObj, condition] = logic[operator];
        if (varObj && varObj.var) {
          const collectionName = varObj.var;
          const parsedCondition = parseRule(condition, collectionName);

          if (parsedCondition) {
            if (parsedCondition.rules) {
              return parsedCondition.rules.map((rule: any) => ({
                ...rule,
                field: `${collectionName}.${rule.field}`
              }));
            } else {
              return {
                ...parsedCondition,
                field: `${collectionName}.${parsedCondition.field}`
              };
            }
          }
        }
        return null;
      }

      const [leftOperand, rightOperand] = logic[operator] || [];

      if (leftOperand && leftOperand.var) {
        const field = parentCollection ? leftOperand.var : leftOperand.var;
        const value = Array.isArray(rightOperand) ? rightOperand.join(', ') : rightOperand;
        const queryBuilderOp = mapJsonLogicToQueryBuilder(operator);

        return {
          field: field,
          operator: queryBuilderOp,
          value: value
        };
      }

      return null;
    };

    const result = parseRule(jsonLogic);

    if (Array.isArray(result)) {
      return {
        combinator: 'and',
        rules: result,
        not: false
      };
    }

    if (result && !result.combinator) {
      return {
        combinator: 'and',
        rules: [result],
        not: false
      };
    }

    return result || initialQuery;
  };

  const formatQueryToJsonLogic = (query: RuleGroupType) => {
    const mapOperatorToJsonLogic = (operator: string): string => {
      const operatorMap: { [key: string]: string } = {
        '=': '==',
        '!=': '!=',
        '<': '<',
        '<=': '<=',
        '>': '>',
        '>=': '>=',
        'contains': 'in',
        'beginsWith': 'startsWith',
        'endsWith': 'endsWith',
        'doesNotContain': '!in',
        'doesNotBeginWith': '!startsWith',
        'doesNotEndWith': '!endsWith',
        'null': '==',
        'notNull': '!=',
        'in': 'in',
        'notIn': '!in',
        'between': 'between',
        'notBetween': '!between'
      };
      return operatorMap[operator] || operator;
    };

    const processRule = (rule: any): any => {
      if ('rules' in rule) {
        // This is a group
        const combinator = rule.combinator.toLowerCase();
        const processedRules = rule.rules.map(processRule).filter(Boolean);

        // Group rules by collection
        const collectionRules: { [key: string]: any[] } = {};
        const topLevelRules: any[] = [];

        processedRules.forEach((processedRule: any) => {
          if (processedRule._collection) {
            const collection = processedRule._collection;
            if (!collectionRules[collection]) {
              collectionRules[collection] = [];
            }
            collectionRules[collection].push(processedRule.rule);
          } else {
            topLevelRules.push(processedRule);
          }
        });

        Object.keys(collectionRules).forEach(collection => {
          const collectionConditions = collectionRules[collection];
          topLevelRules.push({
            "some": [
              { "var": collection },
              collectionConditions.length === 1
                ? collectionConditions[0]
                : { [combinator]: collectionConditions }
            ]
          });
        });

        if (topLevelRules.length === 0) return null;
        if (topLevelRules.length === 1) return topLevelRules[0];
        return { [combinator]: topLevelRules };
      } else {
        const { field, operator, value } = rule;

        const parts = field.split('.');
        if (parts.length > 1) {
          const collection = parts[0];
          const property = parts[1];

          // Map operator to JSON Logic format
          const jsonLogicOp = mapOperatorToJsonLogic(operator);

          let ruleObj;
          if (jsonLogicOp === 'in' && typeof value === 'string') {
            // Handle "in" operator with array values (comma-separated string to array)
            const arrayValue = value.split(',').map(v => v.trim());
            ruleObj = {
              [jsonLogicOp]: [
                { "var": property },
                arrayValue
              ]
            };
          } else {
            ruleObj = {
              [jsonLogicOp]: [
                { "var": property },
                value
              ]
            };
          }

          return {
            _collection: collection,
            rule: ruleObj
          };
        } else {
          const jsonLogicOp = mapOperatorToJsonLogic(operator);
          return {
            [jsonLogicOp]: [
              { "var": field },
              value
            ]
          };
        }
      }
    };

    return processRule(query);
  };

  const fields: Field[] = useMemo(() => {
    return ruleBuilderFields.map((ruleField: RuleBuilderField) => ({
      name: ruleField.name || '',
      label: ruleField.label || '',
      inputType: ruleField.inputType || 'text',
      operators: ruleField.operators?.map(op => ({
        name: mapJsonLogicToQueryBuilder(op.name || ''),
        label: op.label || ''
      })),
      className: ruleField.name?.includes('.') ? 'collection-field' : ''
    }));
  }, [ruleBuilderFields]);

  useEffect(() => {
    if (rule) {
      setFormData({
        name: rule.name || '',
        description: rule.description || '',
        isActive: rule.isActive ?? true,
      });

      if (rule.ruleJson) {
        try {
          const parsedRule = JSON.parse(rule.ruleJson);


          if (parsedRule && typeof parsedRule === 'object' && 'rules' in parsedRule && 'combinator' in parsedRule) {
            setQuery(parsedRule);
          } else if (parsedRule && typeof parsedRule === 'object') {
            console.log('Converting JSON Logic to QueryBuilder format:', parsedRule);
            const convertedQuery = convertJsonLogicToQueryBuilder(parsedRule);
            console.log('Converted query:', convertedQuery);
            setQuery(convertedQuery);
          } else {
            console.warn('ruleJson format not recognized, using initial query');
            setQuery(initialQuery);
          }
        } catch (e) {
          console.error('Failed to parse rule JSON:', e);
          setQuery(initialQuery);
        }
      } else {
        setQuery(initialQuery);
      }

      if (rule.updateJson && typeof rule.updateJson === 'string' && rule.updateJson.trim() !== '') {
        try {
          const parsedUpdates = JSON.parse(rule.updateJson) as { updates?: UpdateOperation[] };
          if (parsedUpdates.updates) {
            setUpdateOperations(parsedUpdates.updates);
          } else {
            setUpdateOperations([]);
          }
        } catch (e) {
          console.error('Failed to parse update JSON:', e);
          setUpdateOperations([]);
        }
      } else {
        setUpdateOperations([]);
      }
    } else {
      setFormData({
        name: '',
        description: '',
        isActive: true,
      });
      setQuery(initialQuery);
      setUpdateOperations([]);
    }
  }, [rule]);

  const handleInputChange = (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement>) => {
    const { name, value } = e.target;
    setFormData(prev => ({
      ...prev,
      [name]: value
    }));
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (!rule || !rule.id) return;

    // Format query to JSONLogic with custom formatter
    const jsonLogic = formatQueryToJsonLogic(query);

    const ruleType = updateOperations.length > 0 ? 'Update' : 'Validation';

    const ruleData: RuleFormData = {
      name: formData.name,
      description: formData.description,
      type: ruleType,
      ruleJson: JSON.stringify(jsonLogic),
      isActive: formData.isActive,
      updates: updateOperations.length > 0 ? updateOperations : undefined,
    };

    onSubmit(rule.id, ruleData);
  };

  const handleClose = () => {
    setFormData({
      name: '',
      description: '',
      isActive: true,
    });
    setQuery(initialQuery);
    setUpdateOperations([]);
    onClose();
  };

  const handleAddUpdateOperation = () => {
    setUpdateOperations([
      ...updateOperations,
      {
        target: '',
        operation: UpdateOperationType.Assign,
        sources: [],
        value: ''
      }
    ]);
  };

  const handleRemoveUpdateOperation = (index: number) => {
    setUpdateOperations(updateOperations.filter((_, i) => i !== index));
  };

  const handleUpdateOperationChange = (index: number, field: string, value: any) => {
    const newOps = [...updateOperations];
    newOps[index] = { ...newOps[index], [field]: value };
    setUpdateOperations(newOps);
  };

  return (
    <Modal
      isOpen={isOpen}
      onRequestClose={handleClose}
      contentLabel="Edit Rule"
      className="modal-content rule-builder-modal"
      overlayClassName="modal-overlay"
      ariaHideApp={false}
    >
      <div className="modal-header">
        <h2>Edit Rule</h2>
        <button className="modal-close-btn" onClick={handleClose}>
          ×
        </button>
      </div>

      <form onSubmit={handleSubmit} className="modal-form">
        <div className="form-group">
          <label htmlFor="name">Rule Name *</label>
          <input
            type="text"
            id="name"
            name="name"
            value={formData.name}
            onChange={handleInputChange}
            required
            className="form-input"
            placeholder="Enter rule name"
          />
        </div>

        <div className="form-group">
          <label htmlFor="description">Description</label>
          <textarea
            id="description"
            name="description"
            value={formData.description}
            onChange={handleInputChange}
            className="form-textarea"
            placeholder="Enter rule description"
            rows={3}
          />
        </div>

        <div className="form-group">
          <label>
            <input
              type="checkbox"
              checked={formData.isActive}
              onChange={(e) => setFormData({ ...formData, isActive: e.target.checked })}
            />
            {' '}Active
          </label>
        </div>

        <div className="form-group query-builder-group">
          <label>Rule Conditions</label>
          <div className="query-builder-container">
            {isLoading ? (
              <div className="loading">Loading fields...</div>
            ) : error ? (
              <div className="error">Error loading fields: {error.message}</div>
            ) : (
              <QueryBuilder
                fields={fields}
                query={query}
                onQueryChange={setQuery}
                showCombinatorsBetweenRules={false}
                showNotToggle={false}
                addRuleToNewGroups
              />
            )}
          </div>
        </div>

        <div className="form-group update-operations-group">
          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '10px' }}>
            <label>Update Operations</label>
            <button
              type="button"
              className="btn btn-secondary"
              onClick={handleAddUpdateOperation}
              style={{ padding: '5px 15px', fontSize: '14px' }}
            >
              + Add Operation
            </button>
          </div>

          {updateOperations.length === 0 ? (
            <div style={{ padding: '15px', background: '#f5f5f5', borderRadius: '4px', textAlign: 'center', color: '#666' }}>
              No update operations defined. Click "Add Operation" to define field updates.
            </div>
          ) : (
            <div className="update-operations-list">
              {updateOperations.map((operation, index) => (
                <div key={index} className="update-operation-item" style={{
                  border: '1px solid #ddd',
                  borderRadius: '4px',
                  padding: '15px',
                  marginBottom: '10px',
                  background: '#fafafa'
                }}>
                  <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '10px' }}>
                    <strong>Operation #{index + 1}</strong>
                    <button
                      type="button"
                      className="btn btn-danger"
                      onClick={() => handleRemoveUpdateOperation(index)}
                      style={{ padding: '3px 10px', fontSize: '12px' }}
                    >
                      Remove
                    </button>
                  </div>

                  <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '10px' }}>
                    <div className="form-group">
                      <label style={{ fontSize: '13px' }}>Target Field *</label>
                      <select
                        className="form-input"
                        value={operation.target || ''}
                        onChange={(e) => handleUpdateOperationChange(index, 'target', e.target.value)}
                        style={{ fontSize: '13px' }}
                      >
                        <option value="">Select target field...</option>
                        {fields.map((field) => (
                          <option key={field.name} value={field.name}>
                            {field.label || field.name}
                          </option>
                        ))}
                      </select>
                    </div>

                    <div className="form-group">
                      <label style={{ fontSize: '13px' }}>Operation Type *</label>
                      <select
                        className="form-input"
                        value={operation.operation || UpdateOperationType.Assign}
                        onChange={(e) => handleUpdateOperationChange(index, 'operation', e.target.value as UpdateOperationType)}
                        style={{ fontSize: '13px' }}
                      >
                        <option value={UpdateOperationType.Assign}>Assign</option>
                        <option value={UpdateOperationType.Prefix}>Prefix</option>
                        <option value={UpdateOperationType.Suffix}>Suffix</option>
                        <option value={UpdateOperationType.Concatenate}>Concatenate</option>
                        <option value={UpdateOperationType.SetValue}>Set Value</option>
                      </select>
                    </div>

                    <div className="form-group">
                      <label style={{ fontSize: '13px' }}>
                        Source Field{operation.operation === UpdateOperationType.Concatenate ? 's' : ''}
                        {(operation.operation === UpdateOperationType.Prefix ||
                          operation.operation === UpdateOperationType.Suffix ||
                          operation.operation === UpdateOperationType.Assign ||
                          operation.operation === UpdateOperationType.Concatenate) && ' *'}
                      </label>

                      {operation.operation === UpdateOperationType.Concatenate ? (
                        <>
                          <select
                            className="form-input"
                            value=""
                            onChange={(e) => {
                              if (e.target.value) {
                                const currentSources = operation.sources || [];
                                if (!currentSources.includes(e.target.value)) {
                                  handleUpdateOperationChange(index, 'sources', [...currentSources, e.target.value]);
                                }
                                e.target.value = ''; 
                              }
                            }}
                            style={{ fontSize: '13px' }}
                          >
                            <option value="">Add source field...</option>
                            {fields.map((field) => (
                              <option key={field.name} value={field.name}>
                                {field.label || field.name}
                              </option>
                            ))}
                          </select>

                          {operation.sources && operation.sources.length > 0 && (
                            <div style={{ marginTop: '8px', padding: '8px', background: '#f0f0f0', borderRadius: '4px' }}>
                              <div style={{ fontSize: '11px', color: '#666', marginBottom: '6px', fontWeight: 'bold' }}>
                                Selected fields (in order):
                              </div>
                              {operation.sources.map((source, sourceIndex) => {
                                const field = fields.find(f => f.name === source);
                                return (
                                  <div
                                    key={sourceIndex}
                                    style={{
                                      display: 'flex',
                                      alignItems: 'center',
                                      justifyContent: 'space-between',
                                      padding: '4px 8px',
                                      background: '#fff',
                                      borderRadius: '3px',
                                      marginBottom: '4px',
                                      fontSize: '12px'
                                    }}
                                  >
                                    <span>{sourceIndex + 1}. {field?.label || source}</span>
                                    <button
                                      type="button"
                                      onClick={() => {
                                        const newSources = operation.sources?.filter((_, idx) => idx !== sourceIndex);
                                        handleUpdateOperationChange(index, 'sources', newSources);
                                      }}
                                      style={{
                                        background: 'none',
                                        border: 'none',
                                        color: '#dc3545',
                                        cursor: 'pointer',
                                        padding: '0 4px',
                                        fontSize: '14px'
                                      }}
                                    >
                                      ×
                                    </button>
                                  </div>
                                );
                              })}
                            </div>
                          )}
                          <small style={{ fontSize: '11px', color: '#666', marginTop: '4px', display: 'block' }}>
                            Select fields in the order you want them concatenated
                          </small>
                        </>
                      ) : (
    
                        <>
                          <select
                            className="form-input"
                            value={operation.sources?.[0] || ''}
                            onChange={(e) => {
         
                              handleUpdateOperationChange(index, 'sources', e.target.value ? [e.target.value] : []);
                            }}
                            disabled={operation.operation === UpdateOperationType.SetValue}
                            style={{ fontSize: '13px' }}
                          >
                            <option value="">Select source field...</option>
                            {fields.map((field) => (
                              <option key={field.name} value={field.name}>
                                {field.label || field.name}
                              </option>
                            ))}
                          </select>
                          <small style={{ fontSize: '11px', color: '#666', marginTop: '4px', display: 'block' }}>
                            Select the source field for this operation
                          </small>
                        </>
                      )}
                    </div>

                    <div className="form-group">
                      <label style={{ fontSize: '13px' }}>
                        Value
                        {(operation.operation === UpdateOperationType.Prefix ||
                          operation.operation === UpdateOperationType.Suffix ||
                          operation.operation === UpdateOperationType.SetValue ||
                          operation.operation === UpdateOperationType.Concatenate) && ' *'}
                      </label>
                      <input
                        type="text"
                        className="form-input"
                        placeholder={
                          operation.operation === UpdateOperationType.Prefix ? 'e.g., SE' :
                          operation.operation === UpdateOperationType.Suffix ? 'e.g., _COMPLETE' :
                          operation.operation === UpdateOperationType.Concatenate ? 'e.g., - (separator)' :
                          operation.operation === UpdateOperationType.SetValue ? 'e.g., PROCESSED' :
                          'Not applicable'
                        }
                        value={operation.value || ''}
                        onChange={(e) => handleUpdateOperationChange(index, 'value', e.target.value)}
                        disabled={operation.operation === UpdateOperationType.Assign}
                        style={{ fontSize: '13px' }}
                      />
                      <small style={{ fontSize: '11px', color: '#666', marginTop: '4px', display: 'block' }}>
                        {operation.operation === UpdateOperationType.Prefix && 'Text to add before the source value'}
                        {operation.operation === UpdateOperationType.Suffix && 'Text to add after the source value'}
                        {operation.operation === UpdateOperationType.Concatenate && 'Text to use as separator between fields'}
                        {operation.operation === UpdateOperationType.SetValue && 'Static value to set'}
                        {operation.operation === UpdateOperationType.Assign && 'Not used for Assign operation'}
                      </small>
                    </div>
                  </div>

                  <div style={{ marginTop: '10px', padding: '8px', background: '#e7f3ff', borderRadius: '4px', fontSize: '12px', color: '#004085' }}>
                    <strong>Help:</strong>
                    {operation.operation === UpdateOperationType.Assign && ' Assigns the value from the source field to the target field.'}
                    {operation.operation === UpdateOperationType.Prefix && ' Adds the specified value as a prefix to the source field value.'}
                    {operation.operation === UpdateOperationType.Suffix && ' Adds the specified value as a suffix to the source field value.'}
                    {operation.operation === UpdateOperationType.Concatenate && ' Concatenates multiple source fields using the value as a separator.'}
                    {operation.operation === UpdateOperationType.SetValue && ' Sets the target field to the specified static value.'}
                  </div>
                </div>
              ))}
            </div>
          )}
        </div>

        <div className="modal-actions">
          <button type="button" className="btn btn-secondary" onClick={handleClose}>
            Cancel
          </button>
          <button type="submit" className="btn btn-primary">
            Update Rule
          </button>
        </div>
      </form>
    </Modal>
  );
};

export default EditRuleModal;
